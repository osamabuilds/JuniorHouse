import { DOCUMENT, isPlatformBrowser } from '@angular/common';
import { Injectable, PLATFORM_ID, computed, inject, signal } from '@angular/core';
import { CONSENT_COOKIE, ConsentChoice, consentCookieString, parseConsent, readCookie } from './cookie-consent.model';

/**
 * The visitor's cookie choice (CookieBanner). Read once in the browser; the server never shows the banner because the answer depends on the
 * visitor's own cookie. Optional scripts must ask {@link optionalAllowed} before they load anything (CKB-6).
 */
@Injectable({ providedIn: 'root' })
export class CookieConsentService {
  private readonly document = inject(DOCUMENT);
  private readonly browser = isPlatformBrowser(inject(PLATFORM_ID));

  private readonly stored = signal<ConsentChoice | null>(null);
  private readonly read = signal(false);
  /** True while the banner asks to be shown again, or opened from the footer. */
  private readonly reopened = signal(false);

  readonly choice = this.stored.asReadonly();
  readonly optionalAllowed = computed(() => this.stored() === 'all');
  /** Only after the browser has looked at its cookie: a first visit, or "Cookie settings" pressed. */
  readonly visible = computed(() => this.browser && this.read() && (this.stored() === null || this.reopened()));
  readonly manageOpen = signal(false);

  /** Reads the cookie. Called once the browser has hydrated, so the server HTML and the first browser render agree. */
  load(): void {
    if (!this.browser) return;
    this.stored.set(parseConsent(readCookie(this.document.cookie, CONSENT_COOKIE)));
    this.read.set(true);
  }

  choose(choice: ConsentChoice): void {
    const secure = this.document.location?.protocol === 'https:';
    this.document.cookie = consentCookieString(choice, secure);
    this.stored.set(choice);
    this.reopened.set(false);
    this.manageOpen.set(false);
  }

  /** The footer's "Cookie settings": show the banner again with the choices open (CKB-5). */
  reopen(): void {
    this.reopened.set(true);
    this.manageOpen.set(true);
  }
}
