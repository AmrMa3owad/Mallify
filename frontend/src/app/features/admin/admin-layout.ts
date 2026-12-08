import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Icon, IconName } from '../../shared/components/icon';

interface AdminLink {
  path: string;
  label: string;
  icon: IconName;
  exact: boolean;
}

@Component({
  selector: 'app-admin-layout',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, Icon],
  template: `
    <div class="layout">
      <nav aria-label="Administration">
        <span class="eyebrow">Administration</span>
        @for (link of links; track link.path) {
          <a
            [routerLink]="link.path"
            routerLinkActive="active"
            [routerLinkActiveOptions]="{ exact: link.exact }"
          >
            <app-icon [name]="link.icon" [size]="18" /> {{ link.label }}
          </a>
        }
      </nav>
      <section><router-outlet /></section>
    </div>
  `,
  styles: `
    .layout {
      display: grid;
      grid-template-columns: 13rem 1fr;
      gap: 2rem;
      align-items: start;
    }
    nav {
      position: sticky;
      top: 5.5rem;
      display: flex;
      flex-direction: column;
      gap: 0.2rem;
    }
    nav .eyebrow {
      margin-bottom: 0.5rem;
    }
    nav a {
      display: flex;
      align-items: center;
      gap: 0.6rem;
      padding: 0.55rem 0.75rem;
      border-radius: var(--radius);
      color: var(--text-muted);
      font-weight: 500;
    }
    nav a:hover {
      background: var(--surface-muted);
      color: var(--text);
    }
    nav a.active {
      background: color-mix(in srgb, var(--brand-primary) 12%, transparent);
      color: var(--brand-primary);
    }
    section {
      min-width: 0;
    }
    @media (max-width: 860px) {
      .layout {
        grid-template-columns: 1fr;
      }
      nav {
        position: static;
        flex-direction: row;
        flex-wrap: wrap;
      }
      nav .eyebrow {
        width: 100%;
      }
    }
  `,
})
export class AdminLayout {
  protected readonly links: AdminLink[] = [
    { path: '/admin', label: 'Dashboard', icon: 'chart', exact: true },
    { path: '/admin/products', label: 'Products', icon: 'box', exact: false },
    { path: '/admin/categories', label: 'Categories', icon: 'tag', exact: false },
    { path: '/admin/orders', label: 'Orders', icon: 'receipt', exact: false },
  ];
}
