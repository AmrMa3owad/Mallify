import { HttpClient } from '@angular/common/http';
import { DOCUMENT, inject, Injectable, signal } from '@angular/core';
import { catchError, firstValueFrom, of } from 'rxjs';
import { API_BASE_URL } from '../api/api-base-url';
import { Brand } from '../models';

/** Used when the API cannot be reached, so the app still renders. */
const FALLBACK_BRAND: Brand = {
  name: 'Store',
  tagline: 'Everything you love, in one place.',
  description: '',
  logoUrl: null,
  primaryColor: '#4f46e5',
  accentColor: '#f59e0b',
  currency: 'USD',
  locale: 'en-US',
  supportEmail: null,
};

/** Loads the brand once at start-up and applies its colours and name to the page. */
@Injectable({ providedIn: 'root' })
export class BrandService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = inject(API_BASE_URL);
  private readonly document = inject(DOCUMENT);
  private readonly current = signal<Brand>(FALLBACK_BRAND);

  readonly brand = this.current.asReadonly();

  async load(): Promise<void> {
    const brand = await firstValueFrom(
      this.http.get<Brand>(`${this.apiUrl}/brand`).pipe(catchError(() => of(FALLBACK_BRAND))),
    );
    this.current.set(brand);
    this.apply(brand);
  }

  private apply(brand: Brand): void {
    const root = this.document.documentElement;
    root.style.setProperty('--brand-primary', brand.primaryColor);
    root.style.setProperty('--brand-accent', brand.accentColor);
    root.lang = brand.locale;
    this.document.title = brand.name;
    this.document
      .querySelector('meta[name="description"]')
      ?.setAttribute('content', brand.description);
  }
}
