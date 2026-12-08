import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AdminApi } from '../../core/api/order-api';
import { createLoader } from '../../core/state/load-state';
import { Icon } from '../../shared/components/icon';
import { OrderStatusBadge } from '../../shared/components/order-status-badge';
import { ErrorState, Loading } from '../../shared/components/states';
import { StockBadge } from '../../shared/components/stock-badge';
import { LocalDatePipe } from '../../shared/pipes/local-date.pipe';
import { MoneyPipe } from '../../shared/pipes/money.pipe';
import { ShortIdPipe } from '../../shared/pipes/short-id.pipe';

@Component({
  selector: 'app-dashboard-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterLink,
    Icon,
    OrderStatusBadge,
    StockBadge,
    ErrorState,
    Loading,
    LocalDatePipe,
    MoneyPipe,
    ShortIdPipe,
  ],
  templateUrl: './dashboard-page.html',
  styleUrl: './admin.css',
})
export class DashboardPage {
  private readonly adminApi = inject(AdminApi);
  protected readonly dashboard = createLoader(
    () => null,
    () => this.adminApi.getDashboard(),
  );
}
