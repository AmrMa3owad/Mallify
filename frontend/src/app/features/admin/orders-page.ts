import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { errorMessage } from '../../core/api/error-message';
import { AdminApi } from '../../core/api/order-api';
import {
  NEXT_ORDER_STATUSES,
  Order,
  ORDER_STATUSES,
  OrderQuery,
  OrderStatus,
} from '../../core/models';
import { ToastService } from '../../core/notifications/toast.service';
import { createLoader } from '../../core/state/load-state';
import { OrderStatusBadge } from '../../shared/components/order-status-badge';
import { Pagination } from '../../shared/components/pagination';
import { EmptyState, ErrorState, Loading } from '../../shared/components/states';
import { LocalDatePipe } from '../../shared/pipes/local-date.pipe';
import { MoneyPipe } from '../../shared/pipes/money.pipe';
import { shortId, ShortIdPipe } from '../../shared/pipes/short-id.pipe';

const PAGE_SIZE = 15;

@Component({
  selector: 'app-orders-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterLink,
    OrderStatusBadge,
    Pagination,
    EmptyState,
    ErrorState,
    Loading,
    LocalDatePipe,
    MoneyPipe,
    ShortIdPipe,
  ],
  templateUrl: './orders-page.html',
  styleUrl: './admin.css',
})
export class OrdersPage {
  private readonly adminApi = inject(AdminApi);
  private readonly toast = inject(ToastService);

  protected readonly statuses = ORDER_STATUSES;
  protected readonly nextStatuses = NEXT_ORDER_STATUSES;
  protected readonly status = signal<OrderStatus | undefined>(undefined);
  protected readonly page = signal(1);
  /** ID of the order whose status is being changed, to disable its control meanwhile. */
  protected readonly updating = signal<string | null>(null);

  private readonly query = computed<OrderQuery>(() => ({
    status: this.status(),
    page: this.page(),
    pageSize: PAGE_SIZE,
  }));
  protected readonly orders = createLoader(this.query, (query) =>
    this.adminApi.searchOrders(query),
  );

  protected filterBy(status: OrderStatus | undefined): void {
    this.status.set(status);
    this.page.set(1);
  }

  protected changeStatus(order: Order, status: OrderStatus): void {
    this.updating.set(order.id);
    this.adminApi.changeOrderStatus(order.id, status).subscribe({
      next: () => {
        this.toast.success(`Order #${shortId(order.id)} is now ${status}.`);
        this.updating.set(null);
        this.orders.reload();
      },
      error: (error: unknown) => {
        this.toast.error(errorMessage(error));
        this.updating.set(null);
      },
    });
  }
}
