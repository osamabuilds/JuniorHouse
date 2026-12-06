# Hero eyebrow: tasks

1. [x] Setting key `HeroEyebrow` (10), lookup row, validator rule (60 characters), published document `hero.eyebrow`. Tests: `HeroEyebrowTests` (HERO-1..3).
2. [x] Migration `AddHeroEyebrowSetting` (key row, seed value, draft version). Test: `HeroEyebrowTests` (HERO-4), `StfrMigrationTests` lookup list.
3. [x] Storefront: `hero` on the settings model, built-in launch set, `selectHeroEyebrow`, home hero shows it or nothing. Tests: `home-page.container.spec.ts` (HERO-3, HERO-4).
4. [x] Admin: "Home hero" field and mapping. Tests: `contact-form.component.spec.ts`, `contact.util.spec.ts` (HERO-1).
5. [x] Contract fixture regenerated.
6. [x] Journey: `storefront-hero-eyebrow` (open stack; not run in the build phase, owner decision).
