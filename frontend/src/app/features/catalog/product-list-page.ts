import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CategoryApi, ProductApi } from '../../core/api/catalog-api';
import { ProductQuery, ProductSort } from '../../core/models';
import { createLoader } from '../../core/state/load-state';
import { Pagination } from '../../shared/components/pagination';
import { ProductCard } from '../../shared/components/product-card';
import { EmptyState, ErrorState, Loading } from '../../shared/components/states';

const PAGE_SIZE = 12;

const SORT_OPTIONS: { value: ProductSort; label: string }[] = [
  { value: 'Newest', label: 'Newest' },
  { value: 'PriceLowToHigh', label: 'Price: low to high' },
  { value: 'PriceHighToLow', label: 'Price: high to low' },
  { value: 'Name', label: 'Name' },
];

type FilterParams = Partial<
  Record<'q' | 'category' | 'min' | 'max' | 'inStock' | 'sort' | 'page', string | null>
>;

/** Product catalogue. Every filter lives in the URL, so results can be bookmarked and shared. */
@Component({
  selector: 'app-product-list-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [FormsModule, RouterLink, ProductCard, Pagination, Loading, ErrorState, EmptyState],
  templateUrl: './product-list-page.html',
  styleUrl: './product-list-page.css',
})
export class ProductListPage {
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly productApi = inject(ProductApi);
  private readonly categoryApi = inject(CategoryApi);

  // Query-string parameters, bound by the router.
  readonly q = input<string>();
  readonly category = input<string>();
  readonly min = input<string>();
  readonly max = input<string>();
  readonly inStock = input<string>();
  readonly sort = input<string>();
  readonly page = input<string>();

  protected readonly sortOptions = SORT_OPTIONS;
  protected readonly minPrice = linkedSignal(() => this.min() ?? '');
  protected readonly maxPrice = linkedSignal(() => this.max() ?? '');

  protected readonly query = computed<ProductQuery>(() => ({
    search: this.q(),
    categoryId: this.category(),
    minPrice: toNumber(this.min()),
    maxPrice: toNumber(this.max()),
    inStockOnly: this.inStock() === 'true',
    sort: SORT_OPTIONS.some((option) => option.value === this.sort())
      ? (this.sort() as ProductSort)
      : 'Newest',
    page: Math.max(1, toNumber(this.page()) ?? 1),
    pageSize: PAGE_SIZE,
  }));

  protected readonly hasFilters = computed(() => {
    const query = this.query();
    return !!(
      query.search ||
      query.categoryId ||
      query.minPrice ||
      query.maxPrice ||
      query.inStockOnly
    );
  });

  protected readonly products = createLoader(this.query, (query) => this.productApi.search(query));
  protected readonly categories = createLoader(
    () => null,
    () => this.categoryApi.getAll(),
  );

  protected readonly heading = computed(() => {
    const state = this.categories.state();
    const selected =
      state.status === 'ready' ? state.data.find((c) => c.id === this.category()) : undefined;
    return selected?.name ?? 'All products';
  });

  protected applyPrice(): void {
    this.updateFilters({ min: this.minPrice() || null, max: this.maxPrice() || null });
  }

  protected updateFilters(changes: FilterParams): void {
    // Any filter change starts again from the first page.
    void this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { page: null, ...changes },
      queryParamsHandling: 'merge',
    });
  }

  protected goToPage(page: number): void {
    this.updateFilters({ page: String(page) });
  }

  protected clearFilters(): void {
    void this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { sort: this.sort() ?? null },
    });
  }
}

function toNumber(value: string | undefined): number | undefined {
  const parsed = Number(value);
  return value && Number.isFinite(parsed) && parsed >= 0 ? parsed : undefined;
}
