/** What the visitor chose about optional cookies. Essential cookies need no choice (CookieBanner). */
export type ConsentChoice = 'all' | 'essential';

export const CONSENT_COOKIE = 'romp-consent';
const VERSION = 'v1';
export const CONSENT_MAX_AGE_SECONDS = 60 * 60 * 24 * 365;

export function serializeConsent(choice: ConsentChoice): string {
  return `${VERSION}.${choice}`;
}

/** An unknown or old value is no choice at all, so the visitor is asked again (CKB-4). */
export function parseConsent(value: string | null | undefined): ConsentChoice | null {
  if (value === `${VERSION}.all`) return 'all';
  if (value === `${VERSION}.essential`) return 'essential';
  return null;
}

/** The value of one cookie in a `document.cookie` string, or null. */
export function readCookie(cookieHeader: string, name: string): string | null {
  for (const part of cookieHeader.split(';')) {
    const at = part.indexOf('=');
    if (at > 0 && part.slice(0, at).trim() === name) return decodeURIComponent(part.slice(at + 1).trim());
  }
  return null;
}

/** The `Set-Cookie`-style string for the choice. `Secure` only over HTTPS, so it also works on the local http stack. */
export function consentCookieString(choice: ConsentChoice, secure: boolean): string {
  return `${CONSENT_COOKIE}=${serializeConsent(choice)}; Max-Age=${CONSENT_MAX_AGE_SECONDS}; Path=/; SameSite=Lax${secure ? '; Secure' : ''}`;
}
