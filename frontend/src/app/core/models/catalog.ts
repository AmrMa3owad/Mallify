export interface Category {
  id: string;
  name: string;
  description: string | null;
  productCount: number;
}

export interface Product {
  id: string;
  name: string;
  description: string;
  price: number;
  imageUrl: string | null;
  stockQuantity: number;
  isActive: boolean;
  categoryId: string;
  categoryName: string;
  createdAtUtc: string;
}

export type ProductSort = 'Newest' | 'PriceLowToHigh' | 'PriceHighToLow' | 'Name';

export interface ProductQuery {
  search?: string;
  categoryId?: string;
  minPrice?: number;
  maxPrice?: number;
  inStockOnly?: boolean;
  includeInactive?: boolean;
  sort?: ProductSort;
  page?: number;
  pageSize?: number;
}

export interface SaveProductRequest {
  name: string;
  description: string;
  price: number;
  imageUrl: string | null;
  stockQuantity: number;
  categoryId: string;
  isActive: boolean;
}

export interface SaveCategoryRequest {
  name: string;
  description: string | null;
}
