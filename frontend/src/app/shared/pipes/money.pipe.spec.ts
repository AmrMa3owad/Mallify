import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { BrandService } from '../../core/brand/brand.service';
import { Brand } from '../../core/models';
import { MoneyPipe } from './money.pipe';

function pipeFor(currency: string, locale: string): MoneyPipe {
  const brand = signal({ currency, locale } as Brand);
  TestBed.configureTestingModule({
    providers: [MoneyPipe, { provide: BrandService, useValue: { brand } }],
  });
  return TestBed.inject(MoneyPipe);
}

describe('MoneyPipe', () => {
  it('formats amounts in the brand currency', () => {
    expect(pipeFor('USD', 'en-US').transform(1234.5)).toBe('$1,234.50');
  });

  it('renders nothing for missing amounts', () => {
    expect(pipeFor('EUR', 'de-DE').transform(null)).toBe('');
  });
});
