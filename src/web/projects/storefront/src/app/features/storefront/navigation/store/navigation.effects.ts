import { Injectable, TransferState, inject, makeStateKey } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { catchError, map, of, switchMap, tap } from 'rxjs';
import { CategoryCount } from '../models/category.model';
import { Home } from '../models/home.model';
import { Menu } from '../models/menu.model';
import { NavigationApi } from '../services/navigation-api.service';
import { NavigationActions } from './navigation.actions';

@Injectable()
export class NavigationEffects {
  static readonly TRANSFER_KEY = makeStateKey<Menu>('navigation-menu');
  static readonly HOME_KEY = makeStateKey<Home>('navigation-home');
  static readonly CATEGORIES_KEY = makeStateKey<readonly CategoryCount[]>('navigation-categories');

  private readonly actions$ = inject(Actions);
  private readonly api = inject(NavigationApi);
  private readonly transfer = inject(TransferState);

  /** Loaded once per request on the server and handed to the browser through TransferState: no client fetch before first paint. */
  readonly loadMenu$ = createEffect(() =>
    this.actions$.pipe(
      ofType(NavigationActions.loadMenu),
      switchMap(() => {
        const transferred = this.transfer.get(NavigationEffects.TRANSFER_KEY, null);
        if (transferred) return of(NavigationActions.loadMenuSuccess({ menu: transferred }));
        return this.api.getMenu().pipe(
          tap((menu) => this.transfer.set(NavigationEffects.TRANSFER_KEY, menu)),
          map((menu) => NavigationActions.loadMenuSuccess({ menu })),
          catchError((e: unknown) => of(NavigationActions.loadMenuFailure({ error: e instanceof Error ? e.message : 'unknown error' }))),
        );
      }),
    ),
  );

  readonly loadHome$ = createEffect(() =>
    this.actions$.pipe(
      ofType(NavigationActions.loadHome),
      switchMap(() => {
        const transferred = this.transfer.get(NavigationEffects.HOME_KEY, null);
        if (transferred) return of(NavigationActions.loadHomeSuccess({ home: transferred }));
        return this.api.getHome().pipe(
          tap((home) => this.transfer.set(NavigationEffects.HOME_KEY, home)),
          map((home) => NavigationActions.loadHomeSuccess({ home })),
          catchError((e: unknown) => of(NavigationActions.loadHomeFailure({ error: e instanceof Error ? e.message : 'unknown error' }))),
        );
      }),
    ),
  );

  /** The category tiles and shortcuts: server-rendered, handed to the browser through TransferState, and a failure only leaves them out. */
  readonly loadCategories$ = createEffect(() =>
    this.actions$.pipe(
      ofType(NavigationActions.loadCategories),
      switchMap(() => {
        const transferred = this.transfer.get(NavigationEffects.CATEGORIES_KEY, null);
        if (transferred) return of(NavigationActions.loadCategoriesSuccess({ categories: transferred }));
        return this.api.getCategories().pipe(
          map((page) => page.items),
          tap((categories) => this.transfer.set(NavigationEffects.CATEGORIES_KEY, categories)),
          map((categories) => NavigationActions.loadCategoriesSuccess({ categories })),
          catchError((e: unknown) => of(NavigationActions.loadCategoriesFailure({ error: e instanceof Error ? e.message : 'unknown error' }))),
        );
      }),
    ),
  );
}
