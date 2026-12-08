import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { OrderApi } from '../../core/api/order-api';
import { createLoader } from '../../core/state/load-state';
import { Icon } from '../../shared/components/icon';
import { OrderStatusBadge } from '../../shared/components/order-status-badge';
import { EmptyState, ErrorState, Loading } from '../../shared/components/states';
import { LocalDatePipe } from '../../shared/pipes/local-date.pipe';
import { MoneyPipe } from '../../shared/pipes/money.pipe';
import { ShortIdPipe } from '../../shared/pipes/short-id.pipe';

@Component({
  selector: 'app-order-list-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterLink,
    Icon,
    OrderStatusBadge,
    EmptyState,
    ErrorState,
    Loading,
    LocalDatePipe,
    MoneyPipe,
    ShortIdPipe,
  ],
  template: `
    <h1>My orders</h1>
    @if (orders.state(); as state) {
      @switch (state.status) {
        @case ('loading') {
          <app-loading />
        }
        @case ('error') {
          <app-error-state [message]="state.message" (retry)="orders.reload()" />
        }
        @case ('ready') {
          @if (state.data.length === 0) {
            <app-empty-state
              icon="receipt"
              title="No orders yet"
              message="When you place an order it will show up here."
            >
              <a routerLink="/products" class="btn btn-primary">Start shopping</a>
            </app-empty-state>
          } @else {
            <ul class="orders">
              @for (order of state.data; track order.id) {
                <li>
                  <a [routerLink]="['/orders', order.id]" class="card order">
                    <div>
                      <strong>Order #{{ order.id | shortId }}</strong>
                      <span class="muted"
                        >{{ order.placedAtUtc | localDate }} · {{ order.items.length }}
                        {{ order.items.length === 1 ? 'item' : 'items' }}</span
                      >
                    </div>
                    <app-order-status-badge [status]="order.status" />
                    <strong class="total">{{ order.total | money }}</strong>
                    <app-icon name="arrowRight" [size]="18" />
                  </a>
                </li>
              }
            </ul>
          }
        }
      }
    }
  `,
  styles: `
    .orders {
      list-style: none;
      padding: 0;
      margin: 0;
      display: flex;
      flex-direction: column;
      gap: 0.75rem;
    }
    .order {
      display: grid;
      grid-template-columns: 1fr auto 7rem auto;
      align-items: center;
      gap: 1.25rem;
      color: var(--text);
      transition: border-color 0.2s;
    }
    .order:hover {
      border-color: var(--brand-primary);
    }
    .order div {
      display: flex;
      flex-direction: column;
      gap: 0.2rem;
    }
    .total {
      text-align: right;
    }
    @media (max-width: 600px) {
      .order {
        grid-template-columns: 1fr auto;
      }
      .total,
      app-icon {
        display: none;
      }
    }
  `,
})
export class OrderListPage {
  private readonly orderApi = inject(OrderApi);
  protected readonly orders = createLoader(
    () => null,
    () => this.orderApi.getMine(),
  );
}
