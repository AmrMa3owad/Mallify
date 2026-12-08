import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

const LOW_STOCK_THRESHOLD = 5;

@Component({
  selector: 'app-stock-badge',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<span class="badge" [class]="'badge badge-' + tone()">{{ label() }}</span>`,
})
export class StockBadge {
  readonly quantity = input.required<number>();
  /** Show the exact quantity, for staff screens. */
  readonly showCount = input(false);

  protected readonly tone = computed(() => {
    const quantity = this.quantity();
    if (quantity === 0) return 'danger';
    return quantity <= LOW_STOCK_THRESHOLD ? 'warning' : 'success';
  });

  protected readonly label = computed(() => {
    const quantity = this.quantity();
    if (quantity === 0) return 'Out of stock';
    if (quantity <= LOW_STOCK_THRESHOLD) return `Only ${quantity} left`;
    return this.showCount() ? `${quantity} in stock` : 'In stock';
  });
}
