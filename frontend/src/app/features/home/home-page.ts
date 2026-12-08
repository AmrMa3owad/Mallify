import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CategoryApi, ProductApi } from '../../core/api/catalog-api';
import { BrandService } from '../../core/brand/brand.service';
import { createLoader } from '../../core/state/load-state';
import { Icon, IconName } from '../../shared/components/icon';
import { ProductCard } from '../../shared/components/product-card';
import { ErrorState, Loading } from '../../shared/components/states';

const FEATURED_COUNT = 8;

@Component({
  selector: 'app-home-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, Icon, ProductCard, Loading, ErrorState],
  templateUrl: './home-page.html',
  styleUrl: './home-page.css',
})
export class HomePage {
  private readonly productApi = inject(ProductApi);
  private readonly categoryApi = inject(CategoryApi);
  protected readonly brand = inject(BrandService).brand;

  protected readonly categories = createLoader(
    () => null,
    () => this.categoryApi.getAll(),
  );
  protected readonly newArrivals = createLoader(
    () => null,
    () => this.productApi.search({ sort: 'Newest', pageSize: FEATURED_COUNT, inStockOnly: true }),
  );

  protected readonly perks: { icon: IconName; title: string; text: string }[] = [
    { icon: 'truck', title: 'Free delivery', text: 'On every order, with no minimum spend.' },
    { icon: 'shield', title: 'Secure checkout', text: 'Your details are protected end to end.' },
    { icon: 'refresh', title: 'Easy returns', text: 'Changed your mind? Return within 30 days.' },
  ];
}
