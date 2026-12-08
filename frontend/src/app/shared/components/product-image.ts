import { ChangeDetectionStrategy, Component, computed, input, signal } from '@angular/core';

const GOLDEN_ANGLE = 137.508;

/**
 * Shows the product photo, or a tasteful generated placeholder when there is no image
 * (or it fails to load). The placeholder colour is derived from the category name.
 */
@Component({
  selector: 'app-product-image',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @if (imageUrl() && !failed()) {
      <img [src]="imageUrl()" [alt]="name()" loading="lazy" (error)="failed.set(true)" />
    } @else {
      <div class="placeholder" [style.--hue]="hue()" role="img" [attr.aria-label]="name()">
        <span class="initials">{{ initials() }}</span>
        <span class="label">{{ categoryName() }}</span>
      </div>
    }
  `,
  styles: `
    :host {
      display: block;
      aspect-ratio: 1;
      overflow: hidden;
      border-radius: inherit;
      background: var(--surface-muted);
      container-type: inline-size;
    }
    img {
      width: 100%;
      height: 100%;
      object-fit: cover;
      display: block;
    }
    .placeholder {
      width: 100%;
      height: 100%;
      display: grid;
      place-content: center;
      gap: 0.25rem;
      text-align: center;
      background: linear-gradient(
        135deg,
        hsl(var(--hue) 70% 92%),
        hsl(calc(var(--hue) + 40) 75% 82%)
      );
      color: hsl(var(--hue) 45% 30%);
    }
    .initials {
      font-size: clamp(0.9rem, 22cqi, 3.5rem);
      font-weight: 800;
      letter-spacing: -0.02em;
      line-height: 1;
    }
    .label {
      font-size: 0.75rem;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.08em;
      opacity: 0.7;
    }
    @container (max-width: 8rem) {
      .label {
        display: none;
      }
    }
  `,
})
export class ProductImage {
  readonly name = input.required<string>();
  readonly imageUrl = input<string | null>(null);
  readonly categoryName = input('');

  protected readonly failed = signal(false);

  protected readonly initials = computed(() =>
    this.name()
      .split(/\s+/)
      .filter((word) => /^[A-Za-z0-9]/.test(word))
      .slice(0, 2)
      .map((word) => word[0].toUpperCase())
      .join(''),
  );

  /** Spreads names around the colour wheel using the golden angle, so neighbouring categories differ. */
  protected readonly hue = computed(() => {
    let hash = 0;
    for (const char of this.categoryName() || this.name()) {
      hash = (hash * 31 + char.charCodeAt(0)) >>> 0;
    }
    return Math.round((hash * GOLDEN_ANGLE) % 360);
  });
}
