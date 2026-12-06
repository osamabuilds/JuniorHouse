# Web

This project was generated using [Angular CLI](https://github.com/angular/angular-cli) version 22.2.0.

## Development server

To start a local development server, run:

```bash
ng serve
```

Once the server is running, open your browser and navigate to `http://localhost:4200/`. The application will automatically reload whenever you modify any of the source files.

## Code scaffolding

Angular CLI includes powerful code scaffolding tools. To generate a new component, run:

```bash
ng generate component component-name
```

For a complete list of available schematics (such as `components`, `directives`, or `pipes`), run:

```bash
ng generate --help
```

## Building

To build the project run:

```bash
ng build
```

This will compile your project and store the build artifacts in the `dist/` directory. By default, the production build optimizes your application for performance and speed.

## Running unit tests

To execute unit tests with the [Vitest](https://vitest.dev/) test runner, use the following command:

```bash
ng test
```

## Running end-to-end tests

For end-to-end (e2e) testing, run:

```bash
ng e2e
```

Angular CLI does not come with an end-to-end testing framework by default. You can choose one that suits your needs.

## Additional Resources

For more information on using the Angular CLI, including detailed command references, visit the [Angular CLI Overview and Command Reference](https://angular.dev/tools/cli) page.

## Visual check against the design cards

`e2e/journeys/design-compare.e2e.spec.ts` screenshots the built storefront at 390, 768 and 1280 px next to the matching
`docs/design-system/components/<Name>/preview.html` and writes one side-by-side image per route and width, plus an
`index.html`, to `test-results/visual/<timestamp>/` (git-ignored). It is a review aid: it never compares pixels, and it
only runs when you opt in. The route and card map is `e2e/visual/routes.ts`.

```powershell
docker compose up -d              # storefront on http://localhost:4000 (from the repo root)
$env:VISUAL_CHECK = '1'; npx playwright test e2e/journeys/design-compare
```

`STOREFRONT_BASE_URL` and `VISUAL_PRODUCT_PATH` override the address and the product page used.
