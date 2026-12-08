import { Product } from './catalog';
import { Order } from './order';

export interface Dashboard {
  revenue: number;
  orderCount: number;
  productCount: number;
  customerCount: number;
  recentOrders: Order[];
  lowStockProducts: Product[];
}
