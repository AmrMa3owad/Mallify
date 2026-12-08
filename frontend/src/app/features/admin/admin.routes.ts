import { Routes } from '@angular/router';
import { AdminLayout } from './admin-layout';

export const ADMIN_ROUTES: Routes = [
  {
    path: '',
    component: AdminLayout,
    children: [
      {
        path: '',
        title: 'Dashboard',
        loadComponent: () => import('./dashboard-page').then((m) => m.DashboardPage),
      },
      {
        path: 'products',
        title: 'Manage products',
        loadComponent: () => import('./products-page').then((m) => m.ProductsPage),
      },
      {
        path: 'products/new',
        title: 'New product',
        loadComponent: () => import('./product-form-page').then((m) => m.ProductFormPage),
      },
      {
        path: 'products/:id/edit',
        title: 'Edit product',
        loadComponent: () => import('./product-form-page').then((m) => m.ProductFormPage),
      },
      {
        path: 'categories',
        title: 'Manage categories',
        loadComponent: () => import('./categories-page').then((m) => m.CategoriesPage),
      },
      {
        path: 'orders',
        title: 'Manage orders',
        loadComponent: () => import('./orders-page').then((m) => m.OrdersPage),
      },
    ],
  },
];
