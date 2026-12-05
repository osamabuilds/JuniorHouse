import { TestBed } from '@angular/core/testing';
import { Store, provideStore } from '@ngrx/store';
import { SiteSettingsActions, provideSiteSettings } from '../../features/storefront/site-settings';
import { launchSettings } from '../../shared/data/launch-settings';
import { WhatsappHelpComponent } from './whatsapp-help.component';

function render(whatsapp: string): HTMLElement {
  TestBed.configureTestingModule({ providers: [provideStore({}), provideSiteSettings()] });
  const settings = { ...launchSettings, brand: { ...launchSettings.brand, whatsapp } };
  TestBed.inject(Store).dispatch(SiteSettingsActions.loadSuccess({ settings, source: 'api' }));
  const f = TestBed.createComponent(WhatsappHelpComponent);
  f.detectChanges();
  return f.nativeElement as HTMLElement;
}

describe('WhatsappHelpComponent (design v10.5 step 4, WA-1..3)', () => {
  it('WA-1 shows a link to the configured WhatsApp number named "Size help"', () => {
    const a = render('923315613217').querySelector<HTMLAnchorElement>('a.rp-wa')!;
    expect(a.getAttribute('href')).toBe('https://wa.me/923315613217');
    expect(a.textContent).toContain('Size help');
    expect(a.getAttribute('rel')).toContain('noopener');
  });

  it('WA-2 renders nothing when no valid number is set (the feature stays hidden)', () => {
    expect(render('').querySelector('a')).toBeNull();
    TestBed.resetTestingModule();
    expect(render('not-a-number').querySelector('a')).toBeNull();
  });

  it('WA-3 the link has an accessible name that says it opens WhatsApp', () => {
    const a = render('923315613217').querySelector('a.rp-wa')!;
    expect(a.getAttribute('aria-label')).toBe('Size help on WhatsApp');
  });
});
