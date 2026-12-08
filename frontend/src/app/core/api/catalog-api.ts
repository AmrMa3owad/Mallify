import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import {
  Category,
  PagedResult,
  Product,
  ProductQuery,
  SaveCategoryRequest,
  SaveProductRequest,
} from '../models';
import { API_BASE_URL } from './api-base-url';
import { toHttpParams } from './http-params';

@Injectable({ providedIn: 'root' })
export class ProductApi {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_BASE_URL)}/products`;

  search(query: ProductQuery): Observable<PagedResult<Product>> {
    return this.http.get<PagedResult<Product>>(this.url, { params: toHttpParams(query) });
  }

  get(id: string): Observable<Product> {
    return this.http.get<Product>(`${this.url}/${id}`);
  }

  create(request: SaveProductRequest): Observable<Product> {
    return this.http.post<Product>(this.url, request);
  }

  update(id: string, request: SaveProductRequest): Observable<Product> {
    return this.http.put<Product>(`${this.url}/${id}`, request);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}

@Injectable({ providedIn: 'root' })
export class CategoryApi {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_BASE_URL)}/categories`;

  getAll(): Observable<Category[]> {
    return this.http.get<Category[]>(this.url);
  }

  create(request: SaveCategoryRequest): Observable<Category> {
    return this.http.post<Category>(this.url, request);
  }

  update(id: string, request: SaveCategoryRequest): Observable<Category> {
    return this.http.put<Category>(`${this.url}/${id}`, request);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
