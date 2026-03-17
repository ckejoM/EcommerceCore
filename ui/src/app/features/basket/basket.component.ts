import { Component, inject } from '@angular/core';
import { BasketService } from './basket.service';
import { AsyncPipe, NgIf, NgFor } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-basket',
  standalone: true,
  imports: [AsyncPipe, NgIf, NgFor, RouterLink],
  templateUrl: './basket.component.html',
  styleUrl: './basket.component.scss'
})
export class BasketComponent {
basketService = inject(BasketService);
}
