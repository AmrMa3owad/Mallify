import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { Icon, IconName } from './icon';

@Component({
  selector: 'app-loading',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<div class="spinner" role="status">
    <span class="visually-hidden">{{ label() }}</span>
  </div>`,
  styles: `
    :host {
      display: grid;
      place-items: center;
      padding: 4rem 1rem;
    }
    .spinner {
      width: 2.5rem;
      height: 2.5rem;
      border-radius: 50%;
      border: 3px solid var(--border);
      border-top-color: var(--brand-primary);
      animation: spin 0.8s linear infinite;
    }
    @keyframes spin {
      to {
        transform: rotate(360deg);
      }
    }
  `,
})
export class Loading {
  readonly label = input('Loading…');
}

/** A friendly message for "nothing here yet" situations, with room for an action button. */
@Component({
  selector: 'app-empty-state',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [Icon],
  template: `
    <div class="circle"><app-icon [name]="icon()" [size]="28" /></div>
    <h2>{{ title() }}</h2>
    @if (message()) {
      <p class="muted">{{ message() }}</p>
    }
    <ng-content />
  `,
  styles: `
    :host {
      display: flex;
      flex-direction: column;
      align-items: center;
      text-align: center;
      gap: 0.75rem;
      padding: 4rem 1rem;
    }
    .circle {
      display: grid;
      place-items: center;
      width: 4rem;
      height: 4rem;
      border-radius: 50%;
      background: color-mix(in srgb, var(--brand-primary) 12%, transparent);
      color: var(--brand-primary);
    }
    h2 {
      margin: 0;
      font-size: 1.25rem;
    }
    p {
      margin: 0;
      max-width: 28rem;
    }
  `,
})
export class EmptyState {
  readonly icon = input<IconName>('box');
  readonly title = input.required<string>();
  readonly message = input('');
}

@Component({
  selector: 'app-error-state',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [EmptyState],
  template: `
    <app-empty-state icon="alert" title="Something went wrong" [message]="message()">
      <button type="button" class="btn btn-outline" (click)="retry.emit()">Try again</button>
    </app-empty-state>
  `,
})
export class ErrorState {
  readonly message = input.required<string>();
  readonly retry = output<void>();
}
