import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, map } from 'rxjs';

export interface CartItem {
  productId: string;
  productName: string;
  unitPrice: number;
  quantity: number;
}

@Injectable({
  providedIn: 'root'
})
export class BasketService {
  private http = inject(HttpClient);
  
  // The reactive state of our cart
  private cartItems = new BehaviorSubject<CartItem[]>([]);
  private buyerId = 'user-jovan-123';
  private apiBaseUrl = 'https://localhost:7073/api'; 

  // Observables for components to subscribe to
  cartItems$ = this.cartItems.asObservable();
  cartTotal$ = this.cartItems$.pipe(
    map(items => items.reduce((total, item) => total + (item.unitPrice * item.quantity), 0))
  );
  cartCount$ = this.cartItems$.pipe(
    map(items => items.reduce((count, item) => count + item.quantity, 0))
  );

  addToCart(item: CartItem) {
    const currentItems = this.cartItems.value;
    const existingItem = currentItems.find(x => x.productId === item.productId);

    if (existingItem) {
      existingItem.quantity += item.quantity;
      this.cartItems.next([...currentItems]);
    } else {
      this.cartItems.next([...currentItems, item]);
    }

    // Sync to .NET Redis endpoint
    this.http.post(`${this.apiBaseUrl}/basket`, {
      buyerId: this.buyerId,
      items: this.cartItems.value
    }).subscribe();
  }
  checkout() {
    const command = {
      buyerId: this.buyerId,
      items: this.cartItems.value
    };

    return this.http.post(`${this.apiBaseUrl}/orders/checkout`, command);
  }

  clearLocalCart() {
    this.cartItems.next([]);
  }
}