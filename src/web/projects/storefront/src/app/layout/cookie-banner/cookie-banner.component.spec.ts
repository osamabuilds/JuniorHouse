import { DOCUMENT } from '@angular/common';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { CookieBannerComponent } from './cookie-banner.component';
import { CookieConsentService } from './cookie-consent.service';

function clearCookie(): void {
  document.cookie = 'romp-consent=; Max-Age=0; Path=/';
}

async function render() {
  TestBed.configureTestingModule({ providers: [provideRouter([])] });
  const fixture = TestBed.createComponent(CookieBannerComponent);
  await fixture.whenStable();
  fixture.detectChanges();
  const el = fixture.nativeElement as HTMLElement;
  return { fixture, el, consent: TestBed.inject(CookieConsentService) };
}

const button = (el: HTMLElement, name: string) => [...el.querySelectorAll('button')].find((b) => b.textContent?.trim() === name) as HTMLButtonElement;

describe('CookieBannerComponent', () => {
  beforeEach(clearCookie);
  afterEach(clearCookie);

  it('CKB-1 a first visit shows a labelled region with three equal buttons, and only Accept all is marigold', async () => {
    const { el } = await render();

    const region = el.querySelector('section[role="region"]')!;
    expect(region.getAttribute('aria-label')).toBe('Cookie preferences');
    expect(region.getAttribute('aria-modal')).toBeNull();
    expect(el.querySelector('h2')!.textContent).toContain('We use cookies');
    expect(el.querySelector('a[href="/privacy"]')).not.toBeNull();
    const names = [...el.querySelectorAll('.rp-cookie__acts button')].map((b) => b.textContent!.trim());
    expect(names).toEqual(['Manage', 'Reject optional', 'Accept all']);
    const marigold = [...el.querySelectorAll('.rp-cookie__acts .rp-btn--action')].map((b) => b.textContent!.trim());
    expect(marigold).toEqual(['Accept all']);
    const sizes = new Set([...el.querySelectorAll('.rp-cookie__acts button')].map((b) => b.classList.contains('rp-btn--sm')));
    expect(sizes).toEqual(new Set([true]));
  });

  it('CKB-2 Accept all stores all and the banner goes; Reject optional stores essential', async () => {
    const first = await render();
    button(first.el, 'Accept all').click();
    first.fixture.detectChanges();

    expect(document.cookie).toContain('romp-consent=v1.all');
    expect(first.el.querySelector('.rp-cookie')).toBeNull();
    expect(first.consent.optionalAllowed()).toBe(true);

    clearCookie();
    TestBed.resetTestingModule();
    const second = await render();
    button(second.el, 'Reject optional').click();
    second.fixture.detectChanges();

    expect(document.cookie).toContain('romp-consent=v1.essential');
    expect(second.consent.optionalAllowed()).toBe(false);
  });

  it('CKB-3 Manage lists the essential cookies and a labelled switch that is off, and Save choices stores it', async () => {
    const { el, fixture } = await render();
    button(el, 'Manage').click();
    fixture.detectChanges();

    expect(el.textContent).toContain('romp-guest');
    expect(el.textContent).toContain('rc-access');
    const sw = el.querySelector<HTMLInputElement>('input[role="switch"]')!;
    expect(sw.checked).toBe(false);
    expect(el.querySelector(`label[for="${sw.id}"]`)).not.toBeNull();
    sw.checked = true;
    sw.dispatchEvent(new Event('change'));
    button(el, 'Save choices').click();
    fixture.detectChanges();

    expect(document.cookie).toContain('romp-consent=v1.all');
  });

  it('CKB-4 a stored choice means no banner on the next visit', async () => {
    document.cookie = 'romp-consent=v1.essential; Path=/';
    const { el, consent } = await render();

    expect(el.querySelector('.rp-cookie')).toBeNull();
    expect(consent.choice()).toBe('essential');
  });

  it('CKB-5 reopen shows the banner again with the choices open, and CKB-6 nothing optional is allowed before a choice', async () => {
    const { el, fixture, consent } = await render();
    expect(consent.optionalAllowed()).toBe(false);
    button(el, 'Accept all').click();
    fixture.detectChanges();
    expect(el.querySelector('.rp-cookie')).toBeNull();

    consent.reopen();
    fixture.detectChanges();

    expect(el.querySelector('.rp-cookie')).not.toBeNull();
    expect(el.querySelector<HTMLInputElement>('input[role="switch"]')!.checked).toBe(true);
    expect(TestBed.inject(DOCUMENT).activeElement).not.toBeNull();
  });

  it('CKB-8 Reject optional is one press in the same row as Accept all', async () => {
    const { el } = await render();
    const row = el.querySelector('.rp-cookie__acts')!;
    expect(button(el, 'Reject optional').parentElement).toBe(row);
    expect(button(el, 'Accept all').parentElement).toBe(row);
  });
});
