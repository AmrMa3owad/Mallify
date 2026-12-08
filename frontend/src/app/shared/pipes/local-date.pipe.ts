import { inject, Pipe, PipeTransform } from '@angular/core';
import { BrandService } from '../../core/brand/brand.service';

type DateStyle = 'date' | 'dateTime';

/** Formats an ISO date in the brand's locale, for example `{{ order.placedAtUtc | localDate }}`. */
@Pipe({ name: 'localDate' })
export class LocalDatePipe implements PipeTransform {
  private readonly locale = inject(BrandService).brand().locale;
  private readonly formats: Record<DateStyle, Intl.DateTimeFormat> = {
    date: new Intl.DateTimeFormat(this.locale, { dateStyle: 'medium' }),
    dateTime: new Intl.DateTimeFormat(this.locale, { dateStyle: 'medium', timeStyle: 'short' }),
  };

  transform(value: string | null | undefined, style: DateStyle = 'date'): string {
    return value ? this.formats[style].format(new Date(value)) : '';
  }
}
