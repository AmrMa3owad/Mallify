export type OrderStatus = 'Placed' | 'Processing' | 'Shipped' | 'Delivered' | 'Cancelled';

/** Mirrors the lifecycle enforced by the API, so the UI only offers valid next steps. */
export const NEXT_ORDER_STATUSES: Record<OrderStatus, readonly OrderStatus[]> = {
  Placed: ['Processing', 'Cancelled'],
  Processing: ['Shipped', 'Cancelled'],
  Shipped: ['Delivered'],
  Delivered: [],
  Cancelled: [],
};

export const ORDER_STATUSES: readonly OrderStatus[] = [
  'Placed',
  'Processing',
  'Shipped',
  'Delivered',
  'Cancelled',
];

export interface Address {
  fullName: string;
  addressLine: string;
  city: string;
  postalCode: string;
  country: string;
  phone: string;
}

export interface OrderItem {
  productId: string;
  productName: string;
  unitPrice: number;
  quantity: number;
  lineTotal: number;
}

export interface Order {
  id: string;
  customerId: string;
  placedAtUtc: string;
  status: OrderStatus;
  total: number;
  canCancel: boolean;
  shippingAddress: Address;
  items: OrderItem[];
}

export interface PlaceOrderRequest {
  items: { productId: string; quantity: number }[];
  shippingAddress: Address;
}

export interface OrderQuery {
  status?: OrderStatus;
  page?: number;
  pageSize?: number;
}
