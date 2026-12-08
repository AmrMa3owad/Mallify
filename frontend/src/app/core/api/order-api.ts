import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import {
  Dashboard,
  Order,
  OrderQuery,
  OrderStatus,
  PagedResult,
  PlaceOrderRequest,
} from '../models';
import { API_BASE_URL } from './api-base-url';
import { toHttpParams } from './http-params';

/** Orders of the signed-in customer. */
@Injectable({ providedIn: 'root' })
export class OrderApi {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_BASE_URL)}/orders`;

  place(request: PlaceOrderRequest): Observable<Order> {
    return this.http.post<Order>(this.url, request);
  }

  getMine(): Observable<Order[]> {
    return this.http.get<Order[]>(this.url);
  }

  get(id: string): Observable<Order> {
    return this.http.get<Order>(`${this.url}/${id}`);
  }

  cancel(id: string): Observable<Order> {
    return this.http.post<Order>(`${this.url}/${id}/cancel`, null);
  }
}

/** Store-wide order management and statistics for administrators. */
@Injectable({ providedIn: 'root' })
export class AdminApi {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_BASE_URL)}/admin`;

  searchOrders(query: OrderQuery): Observable<PagedResult<Order>> {
    return this.http.get<PagedResult<Order>>(`${this.url}/orders`, { params: toHttpParams(query) });
  }

  changeOrderStatus(id: string, status: OrderStatus): Observable<Order> {
    return this.http.patch<Order>(`${this.url}/orders/${id}/status`, { status });
  }

  getDashboard(): Observable<Dashboard> {
    return this.http.get<Dashboard>(`${this.url}/dashboard`);
  }
}
