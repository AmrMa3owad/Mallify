import { computed, effect, inject, Injectable, signal } from '@angular/core';
import { Product } from '../models';
import { BrowserStorage } from '../storage/browser-storage';

const CART_KEY = 'store.cart';
const MAX_PER_LINE = 100;

export interface CartLine {
  productId: string;
  name: string;
  categoryName: string;
  imageUrl: string | null;
  unitPrice: number;
  /** Stock when the item was added; the server re-checks stock when the order is placed. */
  maxQuantity: number;
  quantity: number;
}

/** The shopping cart. Lives in the browser so guests can shop before signing in. */
@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly storage = inject(BrowserStorage);
  private readonly state = signal<CartLine[]>(this.storage.read<CartLine[]>(CART_KEY) ?? []);

  readonly lines = this.state.asReadonly();
  readonly itemCount = computed(() => this.state().reduce((sum, line) => sum + line.quantity, 0));
  readonly subtotal = computed(() =>
    this.state().reduce((sum, line) => sum + line.unitPrice * line.quantity, 0),
  );
  readonly isEmpty = computed(() => this.state().length === 0);

  constructor() {
    effect(() => this.storage.write(CART_KEY, this.state()));
  }

  quantityOf(productId: string): number {
    return this.state().find((line) => line.productId === productId)?.quantity ?? 0;
  }

  add(product: Product, quantity = 1): void {
    const existing = this.state().find((line) => line.productId === product.id);
    if (existing) {
      this.setQuantity(product.id, existing.quantity + quantity);
      return;
    }

    const maxQuantity = Math.min(product.stockQuantity, MAX_PER_LINE);
    const line: CartLine = {
      productId: product.id,
      name: product.name,
      categoryName: product.categoryName,
      imageUrl: product.imageUrl,
      unitPrice: product.price,
      maxQuantity,
      quantity: clamp(quantity, 1, maxQuantity),
    };
    this.state.update((lines) => [...lines, line]);
  }

  setQuantity(productId: string, quantity: number): void {
    if (quantity <= 0) {
      this.remove(productId);
      return;
    }

    this.state.update((lines) =>
      lines.map((line) =>
        line.productId === productId
          ? { ...line, quantity: clamp(quantity, 1, line.maxQuantity) }
          : line,
      ),
    );
  }

  remove(productId: string): void {
    this.state.update((lines) => lines.filter((line) => line.productId !== productId));
  }

  clear(): void {
    this.state.set([]);
  }
}

function clamp(value: number, min: number, max: number): number {
  return Math.max(min, Math.min(max, Math.floor(value)));
}
