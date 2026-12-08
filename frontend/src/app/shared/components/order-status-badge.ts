import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { OrderStatus } from '../../core/models';

const TONES: Record<OrderStatus, string> = {
  Placed: 'info',
  Processing: 'warning',
  Shipped: 'primary',
  Delivered: 'success',
  Cancelled: 'neutral',
};

@Component({
  selector: 'app-order-status-badge',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<span [class]="'badge badge-' + tone()">{{ status() }}</span>`,
})
export class OrderStatusBadge {
  readonly status = input.required<OrderStatus>();
  protected readonly tone = computed(() => TONES[this.status()]);
}
