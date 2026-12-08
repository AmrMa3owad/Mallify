import { TestBed } from '@angular/core/testing';
import { Product } from '../models';
import { BrowserStorage } from '../storage/browser-storage';
import { CartService } from './cart.service';

class MemoryStorage {
  private readonly data = new Map<string, unknown>();
  read<T>(key: string): T | null {
    return (this.data.get(key) as T) ?? null;
  }
  write<T>(key: string, value: T): void {
    this.data.set(key, value);
  }
  remove(key: string): void {
    this.data.delete(key);
  }
}

function product(overrides: Partial<Product> = {}): Product {
  return {
    id: 'p1',
    name: 'Lamp',
    description: 'A lamp.',
    price: 10,
    imageUrl: null,
    stockQuantity: 5,
    isActive: true,
    categoryId: 'c1',
    categoryName: 'Home',
    createdAtUtc: '2026-01-01T00:00:00Z',
    ...overrides,
  };
}

describe('CartService', () => {
  let cart: CartService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [{ provide: BrowserStorage, useClass: MemoryStorage }],
    });
    cart = TestBed.inject(CartService);
  });

  it('adds products and totals them', () => {
    cart.add(product(), 2);
    cart.add(product({ id: 'p2', price: 3.5 }));

    expect(cart.itemCount()).toBe(3);
    expect(cart.subtotal()).toBe(23.5);
  });

  it('merges repeated adds into one line', () => {
    cart.add(product());
    cart.add(product(), 2);

    expect(cart.lines().length).toBe(1);
    expect(cart.quantityOf('p1')).toBe(3);
  });

  it('never exceeds the stock that was available', () => {
    cart.add(product({ stockQuantity: 2 }), 5);
    cart.setQuantity('p1', 10);

    expect(cart.quantityOf('p1')).toBe(2);
  });

  it('removes a line when its quantity drops to zero', () => {
    cart.add(product());
    cart.setQuantity('p1', 0);

    expect(cart.isEmpty()).toBe(true);
  });

  it('can be cleared', () => {
    cart.add(product());
    cart.clear();

    expect(cart.itemCount()).toBe(0);
  });
});
