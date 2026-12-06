import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CategoriesPage } from '../models/category.model';
import { Home } from '../models/home.model';
import { Menu } from '../models/menu.model';

/** HTTP only: the menu the server builds from lookups and the published catalogue. */
@Injectable({ providedIn: 'root' })
export class NavigationApi {
  private readonly http = inject(HttpClient);

  getHome(): Observable<Home> {
    return this.http.get<Home>('/api/storefront/home');
  }

  /** Categories with their counts and pictures for the home page, one page of up to 100 (docs/specs/storefront/category-counts). */
  getCategories(): Observable<CategoriesPage> {
    return this.http.get<CategoriesPage>('/api/storefront/categories', { params: { pageSize: '100' } });
  }

  getMenu(): Observable<Menu> {
    return this.http.get<Menu>('/api/storefront/menu');
  }
}
