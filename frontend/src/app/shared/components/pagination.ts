import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { Icon } from './icon';

const VISIBLE_PAGES = 5;

@Component({
  selector: 'app-pagination',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [Icon],
  template: `
    @if (totalPages() > 1) {
      <nav aria-label="Pagination">
        <button
          type="button"
          class="btn btn-ghost btn-sm"
          [disabled]="page() === 1"
          (click)="pageChange.emit(page() - 1)"
        >
          <app-icon name="arrowLeft" [size]="16" /> Previous
        </button>
        @for (number of pages(); track number) {
          <button
            type="button"
            class="btn btn-sm"
            [class.btn-primary]="number === page()"
            [class.btn-ghost]="number !== page()"
            [attr.aria-current]="number === page() ? 'page' : null"
            (click)="pageChange.emit(number)"
          >
            {{ number }}
          </button>
        }
        <button
          type="button"
          class="btn btn-ghost btn-sm"
          [disabled]="page() === totalPages()"
          (click)="pageChange.emit(page() + 1)"
        >
          Next <app-icon name="arrowRight" [size]="16" />
        </button>
      </nav>
    }
  `,
  styles: `
    nav {
      display: flex;
      flex-wrap: wrap;
      gap: 0.25rem;
      justify-content: center;
      margin-top: 2rem;
    }
  `,
})
export class Pagination {
  readonly page = input.required<number>();
  readonly totalPages = input.required<number>();
  readonly pageChange = output<number>();

  /** A window of page numbers centred on the current page. */
  protected readonly pages = computed(() => {
    const total = this.totalPages();
    const start = Math.max(
      1,
      Math.min(this.page() - Math.floor(VISIBLE_PAGES / 2), total - VISIBLE_PAGES + 1),
    );
    const end = Math.min(total, start + VISIBLE_PAGES - 1);
    return Array.from({ length: end - start + 1 }, (_, index) => start + index);
  });
}
