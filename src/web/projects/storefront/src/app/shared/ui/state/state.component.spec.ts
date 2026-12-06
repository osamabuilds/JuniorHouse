import { TestBed } from '@angular/core/testing';
import { StateComponent, StateTone } from './state.component';

function render(tone: StateTone): HTMLElement {
  const fixture = TestBed.createComponent(StateComponent);
  fixture.componentRef.setInput('tone', tone);
  fixture.componentRef.setInput('heading', 'You are subscribed');
  fixture.componentRef.setInput('lead', 'Thank you.');
  fixture.detectChanges();
  return fixture.nativeElement as HTMLElement;
}

describe('StateComponent', () => {
  it('B-1 shows an icon tile, the page h1 and one sentence, labelled by the heading', () => {
    const el = render('ok');

    expect(el.querySelector('section.rp-state')?.getAttribute('aria-labelledby')).toBe(el.querySelector('h1')?.id);
    expect(el.querySelectorAll('h1')).toHaveLength(1);
    expect(el.querySelector('.rp-state__ico--ok svg.rp-ico')).not.toBeNull();
    expect(el.querySelector('p.rp-lead')?.textContent).toBe('Thank you.');
  });

  it('B-2 announces a success politely and every other outcome as an alert', () => {
    expect(render('ok').querySelector('p.rp-lead')?.getAttribute('role')).toBe('status');
    expect(render('warn').querySelector('p.rp-lead')?.getAttribute('role')).toBe('alert');
    expect(render('bad').querySelector('p.rp-lead')?.getAttribute('role')).toBe('alert');
  });
});
