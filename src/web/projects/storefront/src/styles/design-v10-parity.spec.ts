import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { classesIn, customProperties } from './scss-classes.util';

/** Design v10.5 step 1 (docs/specs/storefront/design-v10-foundation). Runs from src/web, like the other style specs. */
const HANDOFF = join(process.cwd(), '../../docs/design-system/handoff/storefront');
const LIVE = join(process.cwd(), 'projects/storefront/src/styles');
const read = (dir: string, name: string) => readFileSync(join(dir, name), 'utf8');

/** Live-only tokens, each with its reason. */
const LIVE_ONLY_TOKENS: Record<string, string> = {
  '--image-ratio-num': 'the 4:5 ratio as a number, for width = height * ratio sums',
};

/**
 * Handoff classes the live styles do not define yet, with the step that adds them.
 * An entry is removed in the step that defines the class (the second V1-2 test enforces this).
 */
const DEFERRED: Record<string, string> = {
  // Step 2 shell
  'rp-footer__big': 'step 2: not built, chrome-redesign CR-3 (owner) says no decorative wordmark; see Owner to confirm',
  // Step 3 card and listing
  'rp-qadd': 'step 3',
  'rp-qadd--text': 'step 3',
  'rp-qa__h': 'step 3',
  'rp-qa__foot': 'step 3',
  'rp-qa__added': 'step 3',
  'rp-avail__more': 'step 3',
  'rp-ages': 'step 3',
  'rp-age': 'step 3',
  'rp-agebar': 'step 3',
  'rp-agebar__l': 'step 3',
  'rp-ages--inline': 'step 3',
  'rp-filterfab': 'step 3',
  'rp-find': 'step 3',
  'rp-find__p': 'step 3',
  // Step 4 product page
  'rp-gallery__swipe': 'step 4',
  'rp-gallery__grid': 'step 4',
  'rp-size--low': 'step 4',
  'rp-stock': 'step 4',
  'rp-eta': 'step 4',
  'rp-wa-wrap': 'step 4',
  'rp-wa': 'step 4',
  'rp-wa-wrap--inline': 'step 4',
  'rp-quick': 'step 4',
  // Step 5 home
  'rp-offer__eyebrow': 'step 5',
  'rp-offer__big': 'step 5',
  'rp-ranges': 'step 5',
  'rp-cats': 'step 5',
  'rp-cat': 'step 5',
  'rp-cats--tall': 'step 5',
  'rp-hero--compact': 'step 5',
  'rp-look': 'step 5',
  'rp-look__img': 'step 5',
  'rp-look__body': 'step 5',
  'rp-look__name': 'step 5',
  'rp-look__meta': 'step 5',
  'rp-look__go': 'step 5',
  'rp-split--short': 'step 5',
  'rp-splitcol': 'step 5',
  // Step 6 bag and checkout
  'rp-saved': 'step 6',
  'rp-sumrow--sale': 'step 6',
  'rp-progress': 'step 6',
  'rp-lineprice--sale': 'step 6',
  'rp-box': 'step 6',
  'rp-box--soft': 'step 6',
  'rp-minilines': 'step 6',
  'rp-paylist': 'step 6',
  'rp-stack': 'step 6',
  'rp-alert': 'step 6',
  'rp-alert--bad': 'step 6',
  'rp-dl': 'step 6',
  'rp-state': 'step 6',
  'rp-state__ico': 'step 6',
  'rp-state__ico--ok': 'step 6',
  'rp-state__ico--bad': 'step 6',
  'rp-state__ico--warn': 'step 6',
  'rp-state__acts': 'step 6',
  // Step 7 account and the rest
  'rp-timeline': 'step 7',
  'is-done': 'step 7',
  'is-now': 'step 7',
  'rp-account__nav': 'step 7',
  'rp-cards': 'step 7',
  'rp-panel': 'step 7',
  'rp-panel--on': 'step 7',
  'rp-status': 'step 7',
  'rp-status--ok': 'step 7',
  'rp-status--muted': 'step 7',
  'rp-avatar': 'step 7',
  'rp-cookie': 'step 7',
  'rp-bar': 'step 7',
  'rp-bar--mobile': 'step 7',
  'rp-feed': 'step 7',
  'rp-seg': 'step 7',
  'rp-narrow': 'step 7',
  'rp-switchrow': 'step 7',
};

describe('design v10.5 parity (step 1)', () => {
  it('V1-1 every handoff token exists in the live tokens with the same value', () => {
    const handoff = customProperties(read(HANDOFF, '_tokens.scss'));
    const live = customProperties(read(LIVE, '_tokens.scss'));
    const wrong = [...handoff].filter(([name, value]) => live.get(name) !== value).map(([name]) => name);
    expect(wrong).toEqual([]);
  });

  it('V1-1 live tokens beyond the handoff are the listed ones only', () => {
    const handoff = customProperties(read(HANDOFF, '_tokens.scss'));
    const live = customProperties(read(LIVE, '_tokens.scss'));
    const extra = [...live.keys()].filter((name) => !handoff.has(name) && !(name in LIVE_ONLY_TOKENS));
    expect(extra).toEqual([]);
  });

  const handoffClasses = classesIn(read(HANDOFF, '_components.scss'));
  const liveClasses = new Set<string>();
  for (const file of ['_components.scss', '_placeholders.scss', '_dialogs.scss']) {
    classesIn(read(LIVE, file)).forEach((c) => liveClasses.add(c));
  }

  it('V1-2 every handoff class is defined in the live styles or deferred with a reason', () => {
    const missing = [...handoffClasses].filter((c) => !liveClasses.has(c) && !(c in DEFERRED));
    expect(missing).toEqual([]);
  });

  it('V1-2 a deferred class is removed from the list once it is defined', () => {
    const stale = Object.keys(DEFERRED).filter((c) => liveClasses.has(c));
    expect(stale).toEqual([]);
  });

  it('V1-3 raw colours are allowed only in the token and placeholder files', () => {
    const rules = readFileSync(join(LIVE, 'style-rules.spec.ts'), 'utf8');
    expect(rules).toContain("const ALLOWED = ['_tokens.scss', '_placeholders.scss'];");
  });
});
