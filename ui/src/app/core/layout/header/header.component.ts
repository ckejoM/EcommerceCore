import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { BasketService } from '../../../features/basket/basket.service';
import { AsyncPipe, NgIf } from '@angular/common';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [RouterModule, NgIf, AsyncPipe],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss'
})
export class HeaderComponent {
  basketService = inject(BasketService);
 }