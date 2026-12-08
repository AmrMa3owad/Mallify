import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CartService } from '../../core/cart/cart.service';
import { Product } from '../../core/models';
import { ToastService } from '../../core/notifications/toast.service';
import { MoneyPipe } from '../pipes/money.pipe';
import { Icon } from './icon';
import { ProductImage } from './product-image';
import { StockBadge } from './stock-badge';

@Component({
  selector: 'app-product-card',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, MoneyPipe, Icon, ProductImage, StockBadge],
  template: `
    @let item = product();
    <a class="media" [routerLink]="['/products', item.id]" [attr.aria-label]="item.name">
      <app-product-image
        [name]="item.name"
        [imageUrl]="item.imageUrl"
        [categoryName]="item.categoryName"
      />
    </a>
    <div class="body">
      <span class="eyebrow">{{ item.categoryName }}</span>
      <a class="name" [routerLink]="['/products', item.id]">{{ item.name }}</a>
      <app-stock-badge [quantity]="item.stockQuantity" />
      <div class="footer">
        <span class="price">{{ item.price | money }}</span>
        <button
          type="button"
          class="btn btn-primary btn-sm"
          [disabled]="item.stockQuantity === 0"
          (click)="addToCart()"
          [attr.aria-label]="'Add ' + item.name + ' to cart'"
        >
          <app-icon name="cart" [size]="16" /> Add
        </button>
      </div>
    </div>
  `,
  styles: `
    :host {
      display: flex;
      flex-direction: column;
      background: var(--surface);
      border: 1px solid var(--border);
      border-radius: var(--radius-lg);
      overflow: hidden;
      transition:
        box-shadow 0.2s,
        transform 0.2s;
    }
    :host:hover {
      box-shadow: var(--shadow-md);
      transform: translateY(-2px);
    }
    .media {
      display: block;
    }
    .body {
      display: flex;
      flex-direction: column;
      gap: 0.4rem;
      padding: 1rem;
      flex: 1;
    }
    .name {
      font-weight: 600;
      color: var(--text);
      line-height: 1.35;
    }
    .name:hover {
      color: var(--brand-primary);
    }
    .footer {
      margin-top: auto;
      padding-top: 0.5rem;
      display: flex;
      align-items: center;
      justify-content: space-between;
    }
    .price {
      font-size: 1.125rem;
      font-weight: 700;
    }
  `,
})
export class ProductCard {
  private readonly cart = inject(CartService);
  private readonly toast = inject(ToastService);

  readonly product = input.required<Product>();

  protected addToCart(): void {
    this.cart.add(this.product());
    this.toast.success(`${this.product().name} added to your cart.`);
  }
}
