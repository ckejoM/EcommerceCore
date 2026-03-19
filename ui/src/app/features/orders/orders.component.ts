import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { BasketService } from '../basket/basket.service';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [],
  templateUrl: './orders.component.html',
  styleUrl: './orders.component.scss'
})
export class OrdersComponent {
  private basketService = inject(BasketService);
  private router = inject(Router);
  successMessage = '';

  submitOrder() {
    this.basketService.checkout().subscribe({
      next: (response: any) => {
        this.successMessage = `Order successful! ID: ${response.orderId}`;
        this.basketService.clearLocalCart(); // Clear UI state
        // Notice: We don't need to clear Redis manually from the UI. 
        // Our backend MediatR event handles that automatically!
      },
      error: (err) => console.error('Checkout failed', err)
    });
  }
}