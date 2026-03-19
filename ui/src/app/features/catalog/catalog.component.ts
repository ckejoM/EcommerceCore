import { Component, inject, OnInit } from '@angular/core';
import { BasketService } from '../basket/basket.service';
import { AsyncPipe, NgFor, NgIf } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-catalog',
  standalone: true,
  imports: [NgFor, NgIf, AsyncPipe],
  templateUrl: './catalog.component.html',
  styleUrl: './catalog.component.scss'
})
export class CatalogComponent implements OnInit {

  private basketService = inject(BasketService);
  private http = inject(HttpClient);

  private apiUrl = 'https://localhost:7073/api/catalog'; 

  products$!: Observable<any[]>;

  ngOnInit(): void {
    this.products$ = this.http.get<any[]>(this.apiUrl);
  }
  addToCart(product: any) {
    this.basketService.addToCart({
      productId: product.id,
      productName: product.name,
      unitPrice: product.price,
      quantity: 1
    });
  }
}
