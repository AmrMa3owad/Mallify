import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { errorMessage } from '../../core/api/error-message';
import { OrderApi } from '../../core/api/order-api';
import { AuthService } from '../../core/auth/auth.service';
import { Order, OrderStatus } from '../../core/models';
import { ConfirmService } from '../../core/notifications/confirm.service';
import { ToastService } from '../../core/notifications/toast.service';
import { createLoader } from '../../core/state/load-state';
import { Icon } from '../../shared/components/icon';
import { OrderStatusBadge } from '../../shared/components/order-status-badge';
import { ErrorState, Loading } from '../../shared/components/states';
import { LocalDatePipe } from '../../shared/pipes/local-date.pipe';
import { MoneyPipe } from '../../shared/pipes/money.pipe';
import { ShortIdPipe } from '../../shared/pipes/short-id.pipe';

const PROGRESS: readonly OrderStatus[] = ['Placed', 'Processing', 'Shipped', 'Delivered'];

@Component({
  selector: 'app-order-detail-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterLink,
    Icon,
    OrderStatusBadge,
    ErrorState,
    Loading,
    LocalDatePipe,
    MoneyPipe,
    ShortIdPipe,
  ],
  templateUrl: './order-detail-page.html',
  styleUrl: './order-detail-page.css',
})
export class OrderDetailPage {
  private readonly orderApi = inject(OrderApi);
  private readonly toast = inject(ToastService);
  private readonly confirmService = inject(ConfirmService);
  protected readonly auth = inject(AuthService);

  /** Route parameter `:id`. */
  readonly id = input.required<string>();

  protected readonly order = createLoader(this.id, (id) => this.orderApi.get(id));
  protected readonly cancelling = signal(false);
  protected readonly steps = PROGRESS;

  /** Index of the current step on the progress tracker. */
  protected readonly stepIndex = computed(() => {
    const state = this.order.state();
    return state.status === 'ready' ? PROGRESS.indexOf(state.data.status) : -1;
  });

  protected cancel(order: Order): void {
    if (!this.confirmService.confirm('Cancel this order? Items will be returned to stock.')) {
      return;
    }

    this.cancelling.set(true);
    this.orderApi.cancel(order.id).subscribe({
      next: () => {
        this.toast.success('Your order has been cancelled.');
        this.cancelling.set(false);
        this.order.reload();
      },
      error: (error: unknown) => {
        this.toast.error(errorMessage(error));
        this.cancelling.set(false);
      },
    });
  }
}
