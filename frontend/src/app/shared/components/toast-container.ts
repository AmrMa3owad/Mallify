import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { ToastService } from '../../core/notifications/toast.service';
import { Icon } from './icon';

@Component({
  selector: 'app-toast-container',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [Icon],
  template: `
    @for (toast of toasts.toasts(); track toast.id) {
      <div class="toast" [class]="'toast toast-' + toast.kind" role="status">
        <app-icon [name]="toast.kind === 'error' ? 'alert' : 'check'" [size]="18" />
        <span>{{ toast.message }}</span>
        <button type="button" (click)="toasts.dismiss(toast.id)" aria-label="Dismiss">
          <app-icon name="close" [size]="16" />
        </button>
      </div>
    }
  `,
  styles: `
    :host {
      position: fixed;
      right: 1rem;
      bottom: 1rem;
      z-index: 100;
      display: flex;
      flex-direction: column;
      gap: 0.5rem;
      max-width: min(24rem, calc(100vw - 2rem));
    }
    .toast {
      display: flex;
      align-items: center;
      gap: 0.6rem;
      padding: 0.8rem 1rem;
      border-radius: var(--radius);
      background: var(--text);
      color: var(--surface);
      box-shadow: var(--shadow-lg);
      animation: slide-in 0.2s ease-out;
    }
    .toast-success app-icon {
      color: #4ade80;
    }
    .toast-error app-icon {
      color: #f87171;
    }
    .toast-info app-icon {
      color: #60a5fa;
    }
    span {
      flex: 1;
      font-size: 0.9rem;
    }
    button {
      border: 0;
      background: none;
      color: inherit;
      opacity: 0.6;
      cursor: pointer;
      display: grid;
    }
    button:hover {
      opacity: 1;
    }
    @keyframes slide-in {
      from {
        transform: translateY(0.5rem);
        opacity: 0;
      }
    }
  `,
})
export class ToastContainer {
  protected readonly toasts = inject(ToastService);
}
