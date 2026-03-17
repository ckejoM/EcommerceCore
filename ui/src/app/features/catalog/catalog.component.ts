import { Component, inject } from '@angular/core';
import { BasketService } from '../basket/basket.service';
import { NgFor } from '@angular/common';

@Component({
  selector: 'app-catalog',
  standalone: true,
  imports: [NgFor],
  templateUrl: './catalog.component.html',
  styleUrl: './catalog.component.scss'
})
export class CatalogComponent {
private basketService = inject(BasketService);

  // Mocked data (normally fetched from our .NET Catalog API)
  products = [
    { id: '1', name: 'Mechanical Keyboard', description: 'Tactile switches, RGB.', price: 120.00 },
    { id: '2', name: 'Wireless Mouse', description: 'Ultra-lightweight gaming mouse.', price: 80.00 },
    { id: '3', name: 'Desk Mat', description: 'Premium leather desk mat.', price: 35.00 }
  ];

  addToCart(product: any) {
    this.basketService.addToCart({
      productId: product.id,
      productName: product.name,
      unitPrice: product.price,
      quantity: 1
    });
  }
}
