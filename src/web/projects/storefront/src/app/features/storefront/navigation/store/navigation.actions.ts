import { createActionGroup, emptyProps, props } from '@ngrx/store';
import { CategoryCount } from '../models/category.model';
import { Home } from '../models/home.model';
import { Menu } from '../models/menu.model';

export const NavigationActions = createActionGroup({
  source: 'Navigation',
  events: {
    'Load Menu': emptyProps(),
    'Load Menu Success': props<{ menu: Menu }>(),
    'Load Menu Failure': props<{ error: string }>(),
    'Load Home': emptyProps(),
    'Load Home Success': props<{ home: Home }>(),
    'Load Home Failure': props<{ error: string }>(),
    'Load Categories': emptyProps(),
    'Load Categories Success': props<{ categories: readonly CategoryCount[] }>(),
    'Load Categories Failure': props<{ error: string }>(),
  },
});
