import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { BasketService } from '../core/services/basket';
import { OrderService } from '../core/services/order';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './checkout.html',
  styleUrl: './checkout.scss'
})
export class Checkout implements OnInit {
  readonly basketService = inject(BasketService);
  private orderService = inject(OrderService);
  private router = inject(Router);

  loading = false;
  error = '';

  ngOnInit(): void {
    const basketId = localStorage.getItem('basket_id');

    if (basketId) {
      this.basketService.getBasket(basketId);
    }
  }

  async pay(): Promise<void> {
    const basket = this.basketService.basket();

    if (!basket?.id || !basket.items.length) {
      this.error = 'Your request list is empty.';
      return;
    }

    this.loading = true;
    this.error = '';

    try {
      const order = await firstValueFrom(
        this.orderService.placeOrder({
          basketId: basket.id,
          paymentIntentId: null,
          items: basket.items.map(item => ({
            productId: item.productId,
            productName: item.productName,
            price: 0,
            quantity: item.quantity
          }))
        })
      );

      this.basketService.basket.set(null);
      localStorage.removeItem('basket_id');

      this.router.navigate(['/order-confirmation', order.id]);
    } catch (error: any) {
      console.error('Request submission failed:', error);
      this.error =
        error?.error?.message ||
        error?.error?.details ||
        'Unable to submit your request right now.';
    } finally {
      this.loading = false;
    }
  }
}
