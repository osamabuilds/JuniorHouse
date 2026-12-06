import { DOCUMENT } from '@angular/common';
import { ChangeDetectionStrategy, Component, ElementRef, afterNextRender, effect, inject, signal, viewChild } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ButtonDirective } from '../../shared/ui/button/button.directive';
import { CookieConsentService } from './cookie-consent.service';

/**
 * The cookie banner (design system: CookieBanner). A labelled region, not a modal: the page stays usable and focus is never trapped. Manage,
 * Reject optional and Accept all are the same size and one press each; only Accept all is marigold. Essential cookies are listed and always on.
 */
@Component({
  selector: 'rp-cookie-banner',
  imports: [RouterLink, ButtonDirective],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @if (consent.visible()) {
      <section class="rp-cookie" role="region" aria-label="Cookie preferences">
        <div>
          <h2 #heading class="rp-display-xs" tabindex="-1">We use cookies</h2>
          <p class="rp-help rp-cookie__text">
            Essential cookies make the shop work: they keep your bag and keep you signed in. Optional ones help us see how the shop is used.
            <a class="rp-link" routerLink="/privacy">Read more</a>
          </p>
          @if (consent.manageOpen()) {
            <div class="rp-cookie__manage">
              <fieldset class="rp-cookie__group">
                <legend class="rp-eyebrow">Essential (always on)</legend>
                <ul class="rp-cookie__list">
                  <li><code>romp-guest</code> keeps your bag before you sign in.</li>
                  <li><code>rc-access</code> and <code>rc-refresh</code> keep you signed in.</li>
                  <li><code>romp-consent</code> remembers this choice.</li>
                </ul>
              </fieldset>
              <div class="rp-switchrow">
                <span>
                  <label for="rp-cookie-optional"><b>Optional cookies</b></label>
                  <small id="rp-cookie-optional-help" class="rp-help">None are used yet. If we add any, they stay off unless you turn this on.</small>
                </span>
                <input id="rp-cookie-optional" type="checkbox" role="switch" aria-describedby="rp-cookie-optional-help" [checked]="optional()" (change)="optional.set($any($event.target).checked)" />
              </div>
            </div>
          }
        </div>
        <div class="rp-cookie__acts">
          @if (consent.manageOpen()) {
            <button rpBtn="ghost" size="sm" type="button" (click)="save()">Save choices</button>
          } @else {
            <button rpBtn="ghost" size="sm" type="button" (click)="manage()">Manage</button>
          }
          <button rpBtn="ghost" size="sm" type="button" (click)="choose('essential')">Reject optional</button>
          <button rpBtn="action" size="sm" type="button" (click)="choose('all')">Accept all</button>
        </div>
      </section>
    }
  `,
})
export class CookieBannerComponent {
  protected readonly consent = inject(CookieConsentService);
  private readonly document = inject(DOCUMENT);
  private readonly heading = viewChild<ElementRef<HTMLElement>>('heading');
  protected readonly optional = signal(false);

  constructor() {
    afterNextRender(() => {
      this.consent.load();
      this.optional.set(this.consent.optionalAllowed());
    });
    // Reopened from the footer: bring the banner into view and move focus to it, so a keyboard or screen reader user lands on it.
    effect(() => {
      if (this.consent.visible() && this.consent.manageOpen()) {
        this.optional.set(this.consent.optionalAllowed());
        queueMicrotask(() => this.heading()?.nativeElement.focus());
      }
    });
  }

  protected manage(): void {
    this.consent.manageOpen.set(true);
  }

  protected save(): void {
    this.choose(this.optional() ? 'all' : 'essential');
  }

  protected choose(choice: 'all' | 'essential'): void {
    this.consent.choose(choice);
    // The pressed button is gone: send focus to the main content rather than losing it (CKB-2).
    queueMicrotask(() => this.document.getElementById('main')?.focus());
  }
}
