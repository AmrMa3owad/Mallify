import { inject, Pipe, PipeTransform } from '@angular/core';
import { BrandService } from '../../core/brand/brand.service';

/** Formats an amount in the brand's currency and locale, for example `{{ 19.99 | money }}` → "$19.99". */
@Pipe({ name: 'money' })
export class MoneyPipe implements PipeTransform {
  private readonly brand = inject(BrandService).brand();
  private readonly format = new Intl.NumberFormat(this.brand.locale, {
    style: 'currency',
    currency: this.brand.currency,
  });

  transform(amount: number | null | undefined): string {
    return amount === null || amount === undefined ? '' : this.format.format(amount);
  }
}
