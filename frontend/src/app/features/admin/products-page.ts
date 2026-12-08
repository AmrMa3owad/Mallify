import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ProductApi } from '../../core/api/catalog-api';
import { errorMessage } from '../../core/api/error-message';
import { Product, ProductQuery } from '../../core/models';
import { ConfirmService } from '../../core/notifications/confirm.service';
import { ToastService } from '../../core/notifications/toast.service';
import { createLoader } from '../../core/state/load-state';
import { Icon } from '../../shared/components/icon';
import { Pagination } from '../../shared/components/pagination';
import { ProductImage } from '../../shared/components/product-image';
import { EmptyState, ErrorState, Loading } from '../../shared/components/states';
import { StockBadge } from '../../shared/components/stock-badge';
import { MoneyPipe } from '../../shared/pipes/money.pipe';

const PAGE_SIZE = 15;

@Component({
  selector: 'app-products-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    FormsModule,
    RouterLink,
    Icon,
    Pagination,
    ProductImage,
    StockBadge,
    EmptyState,
    ErrorState,
    Loading,
    MoneyPipe,
  ],
  templateUrl: './products-page.html',
  styleUrl: './admin.css',
})
export class ProductsPage {
  private readonly productApi = inject(ProductApi);
  private readonly toast = inject(ToastService);
  private readonly confirmService = inject(ConfirmService);

  protected readonly search = signal('');
  protected readonly page = signal(1);

  private readonly query = computed<ProductQuery>(() => ({
    search: this.search().trim(),
    includeInactive: true,
    sort: 'Name',
    page: this.page(),
    pageSize: PAGE_SIZE,
  }));

  protected readonly products = createLoader(this.query, (query) => this.productApi.search(query));

  protected onSearch(term: string): void {
    this.search.set(term);
    this.page.set(1);
  }

  protected delete(product: Product): void {
    if (
      !this.confirmService.confirm(`Delete "${product.name}"? Past orders keep their copy of it.`)
    ) {
      return;
    }

    this.productApi.delete(product.id).subscribe({
      next: () => {
        this.toast.success(`${product.name} was deleted.`);
        this.products.reload();
      },
      error: (error: unknown) => this.toast.error(errorMessage(error)),
    });
  }
}
