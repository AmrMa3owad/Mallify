import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  input,
  linkedSignal,
} from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { map, of } from 'rxjs';
import { ProductApi } from '../../core/api/catalog-api';
import { PageTitle } from '../../core/brand/brand-title-strategy';
import { CartService } from '../../core/cart/cart.service';
import { Product } from '../../core/models';
import { ToastService } from '../../core/notifications/toast.service';
import { createLoader } from '../../core/state/load-state';
import { Icon } from '../../shared/components/icon';
import { ProductCard } from '../../shared/components/product-card';
import { ProductImage } from '../../shared/components/product-image';
import { QuantityStepper } from '../../shared/components/quantity-stepper';
import { ErrorState, Loading } from '../../shared/components/states';
import { StockBadge } from '../../shared/components/stock-badge';
import { MoneyPipe } from '../../shared/pipes/money.pipe';

const RELATED_COUNT = 4;

@Component({
  selector: 'app-product-detail-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterLink,
    Icon,
    ProductCard,
    ProductImage,
    QuantityStepper,
    StockBadge,
    Loading,
    ErrorState,
    MoneyPipe,
  ],
  templateUrl: './product-detail-page.html',
  styleUrl: './product-detail-page.css',
})
export class ProductDetailPage {
  private readonly productApi = inject(ProductApi);
  private readonly router = inject(Router);
  private readonly toast = inject(ToastService);
  private readonly pageTitle = inject(PageTitle);
  protected readonly cart = inject(CartService);

  /** Route parameter `:id`. */
  readonly id = input.required<string>();

  protected readonly product = createLoader(this.id, (id) => this.productApi.get(id));

  private readonly loaded = computed<Product | null>(() => {
    const state = this.product.state();
    return state.status === 'ready' ? state.data : null;
  });

  /** How many more of this product can go into the cart. */
  protected readonly available = computed(() => {
    const product = this.loaded();
    return product ? Math.max(0, product.stockQuantity - this.cart.quantityOf(product.id)) : 0;
  });

  protected readonly quantity = linkedSignal(() => Math.min(1, this.available()));

  protected readonly related = createLoader(
    () => this.loaded(),
    (product) =>
      product
        ? this.productApi
            .search({ categoryId: product.categoryId, pageSize: RELATED_COUNT + 1 })
            .pipe(
              map((page) =>
                page.items.filter((item) => item.id !== product.id).slice(0, RELATED_COUNT),
              ),
            )
        : of([]),
  );

  constructor() {
    effect(() => {
      const product = this.loaded();
      if (product) {
        this.pageTitle.set(product.name);
      }
    });
  }

  protected addToCart(product: Product, goToCart = false): void {
    this.cart.add(product, this.quantity());
    if (goToCart) {
      void this.router.navigateByUrl('/cart');
    } else {
      this.toast.success(`${product.name} added to your cart.`);
    }
  }
}
