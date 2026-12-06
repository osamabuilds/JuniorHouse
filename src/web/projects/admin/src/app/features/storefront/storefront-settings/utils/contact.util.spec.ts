import { draftSettings } from '@app/testing/storefront-fixtures';
import { cleanSearches, toContactValues, toSettingItems } from './contact.util';

describe('contact values (spec ST-4, S-3)', () => {
  it('reads each setting out of the draft, and treats a missing one as empty', () => {
    const values = toContactValues(draftSettings());

    expect(values).toMatchObject({ brandName: 'Romp', whatsapp: '+923315613217', email: '', announcementOn: false });
    expect(values.popularSearches).toEqual(['Dresses', 'Shorts']);
  });

  it('LST-S1 sends the low-stock threshold as typed (trimmed), empty when unset', () => {
    const values = toContactValues(draftSettings());
    expect(values.lowStockThreshold).toBe('');
    expect(toSettingItems({ ...values, lowStockThreshold: ' 4 ' }).find((i) => i.key === 'LowStockThreshold')?.value).toBe('4');
  });

  it('LOOK-1 sends the featured product address trimmed, empty when unset', () => {
    const values = toContactValues(draftSettings());
    expect(values.featuredProduct).toBe('');
    expect(toSettingItems({ ...values, featuredProduct: ' /girls/dresses/floral-summer-dress ' }).find((i) => i.key === 'FeaturedProduct')?.value).toBe('/girls/dresses/floral-summer-dress');
  });

  it('HERO-1 sends the hero line trimmed, empty when unset', () => {
    const values = toContactValues(draftSettings());
    expect(values.heroEyebrow).toBe('');
    expect(toSettingItems({ ...values, heroEyebrow: '  Eid collection ' }).find((i) => i.key === 'HeroEyebrow')?.value).toBe('Eid collection');
  });

  it('starts empty before the draft has loaded', () => {
    expect(toContactValues(null)).toMatchObject({ brandName: '', popularSearches: [] });
  });

  it('sends every setting, so clearing a field clears it on the shop', () => {
    const items = toSettingItems({ ...toContactValues(draftSettings()), email: '', announcementOn: true, whatsapp: '+92 331 5613217 ' });

    expect(items.map((i) => i.key)).toEqual(['BrandName', 'Tagline', 'Whatsapp', 'Email', 'Hours', 'Announcement', 'AnnouncementOn', 'LowStockThreshold', 'FeaturedProduct', 'HeroEyebrow']);
    expect(items.find((i) => i.key === 'Email')?.value).toBe('');
    expect(items.find((i) => i.key === 'AnnouncementOn')?.value).toBe('true');
    expect(items.find((i) => i.key === 'Whatsapp')?.value).toBe('+923315613217');
  });

  it('drops empty popular searches', () => {
    expect(cleanSearches([' Dresses ', '', '  '])).toEqual(['Dresses']);
  });
});
