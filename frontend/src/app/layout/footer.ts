import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BrandService } from '../core/brand/brand.service';

@Component({
  selector: 'app-footer',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink],
  template: `
    <footer>
      <div class="container grid">
        <div>
          <strong>{{ brand().name }}</strong>
          <p class="muted">{{ brand().tagline }}</p>
        </div>
        <nav aria-label="Footer">
          <a routerLink="/products">All products</a>
          <a routerLink="/orders">My orders</a>
          <a routerLink="/cart">Cart</a>
        </nav>
        @if (brand().supportEmail; as email) {
          <div>
            <span class="muted">Questions?</span>
            <a [href]="'mailto:' + email">{{ email }}</a>
          </div>
        }
      </div>
      <div class="container copyright muted">
        © {{ year }} {{ brand().name }}. All rights reserved.
      </div>
    </footer>
  `,
  styles: `
    footer {
      margin-top: 4rem;
      border-top: 1px solid var(--border);
      background: var(--surface);
      padding: 2.5rem 0 1.5rem;
    }
    .grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(min(12rem, 100%), 1fr));
      gap: 2rem;
    }
    .grid > div,
    nav {
      display: flex;
      flex-direction: column;
      gap: 0.4rem;
    }
    p {
      margin: 0.25rem 0 0;
    }
    nav a {
      color: var(--text-muted);
    }
    nav a:hover {
      color: var(--brand-primary);
    }
    .copyright {
      margin-top: 2rem;
      font-size: 0.85rem;
    }
  `,
})
export class Footer {
  protected readonly brand = inject(BrandService).brand;
  protected readonly year = new Date().getFullYear();
}
