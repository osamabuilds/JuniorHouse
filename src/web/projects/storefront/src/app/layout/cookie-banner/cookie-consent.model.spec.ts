import { CONSENT_COOKIE, consentCookieString, parseConsent, readCookie, serializeConsent } from './cookie-consent.model';

describe('cookie consent model', () => {
  it('CKB-4 stores and reads back both choices, and treats anything else as no choice', () => {
    expect(parseConsent(serializeConsent('all'))).toBe('all');
    expect(parseConsent(serializeConsent('essential'))).toBe('essential');
    for (const bad of [null, undefined, '', 'all', 'v0.all', 'v1.marketing', 'v1.all; x']) expect(parseConsent(bad)).toBeNull();
  });

  it('CKB-4 the cookie lasts 12 months, is for the whole site, Lax, and Secure only over HTTPS', () => {
    const https = consentCookieString('all', true);
    expect(https).toBe(`${CONSENT_COOKIE}=v1.all; Max-Age=31536000; Path=/; SameSite=Lax; Secure`);
    expect(consentCookieString('essential', false)).not.toContain('Secure');
  });

  it('finds one cookie among several', () => {
    expect(readCookie('a=1; romp-consent=v1.essential; b=2', CONSENT_COOKIE)).toBe('v1.essential');
    expect(readCookie('a=1; b=2', CONSENT_COOKIE)).toBeNull();
    expect(readCookie('xromp-consent=v1.all', CONSENT_COOKIE)).toBeNull();
  });
});
