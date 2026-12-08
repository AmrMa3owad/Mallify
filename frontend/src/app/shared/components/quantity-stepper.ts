import { ChangeDetectionStrategy, Component, input, model } from '@angular/core';
import { Icon } from './icon';

@Component({
  selector: 'app-quantity-stepper',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [Icon],
  template: `
    <button
      type="button"
      (click)="change(-1)"
      [disabled]="value() <= min()"
      aria-label="Decrease quantity"
    >
      <app-icon name="minus" [size]="16" />
    </button>
    <span class="value" aria-live="polite">{{ value() }}</span>
    <button
      type="button"
      (click)="change(1)"
      [disabled]="value() >= max()"
      aria-label="Increase quantity"
    >
      <app-icon name="plus" [size]="16" />
    </button>
  `,
  styles: `
    :host {
      display: inline-flex;
      align-items: center;
      border: 1px solid var(--border);
      border-radius: var(--radius);
      background: var(--surface);
    }
    button {
      display: grid;
      place-items: center;
      width: 2.25rem;
      height: 2.25rem;
      border: 0;
      background: none;
      color: var(--text);
      cursor: pointer;
      border-radius: var(--radius);
    }
    button:hover:not(:disabled) {
      background: var(--surface-muted);
    }
    button:disabled {
      opacity: 0.35;
      cursor: not-allowed;
    }
    .value {
      min-width: 2rem;
      text-align: center;
      font-weight: 600;
    }
  `,
})
export class QuantityStepper {
  readonly value = model.required<number>();
  readonly min = input(1);
  readonly max = input(99);

  protected change(delta: number): void {
    this.value.set(Math.min(this.max(), Math.max(this.min(), this.value() + delta)));
  }
}
