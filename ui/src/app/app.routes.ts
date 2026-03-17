import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'catalog', pathMatch: 'full' },
  {
    path: 'catalog',
    title: 'Catalog | EcommerceCore',
    loadComponent: () => import('./features/catalog/catalog.component').then(m => m.CatalogComponent)
  },
  {
    path: 'basket',
    title: 'Basket | EcommerceCore',
    loadComponent: () => import('./features/basket/basket.component').then(m => m.BasketComponent)
  },
  {
    path: 'orders',
    title: 'Checkout | EcommerceCore',
    loadComponent: () => import('./features/orders/orders.component').then(m => m.OrdersComponent)
  },
  { path: '**', redirectTo: 'catalog' }
];