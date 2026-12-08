import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { errorMessage } from '../../core/api/error-message';
import { OrderApi } from '../../core/api/order-api';
import { AuthService } from '../../core/auth/auth.service';
import { CartService } from '../../core/cart/cart.service';
import { Address } from '../../core/models';
import { ToastService } from '../../core/notifications/toast.service';
import { EmptyState } from '../../shared/components/states';
import { FieldError } from '../../shared/forms/field-error';
import { MoneyPipe } from '../../shared/pipes/money.pipe';

const MAX_LENGTH = 120;

@Component({
  selector: 'app-checkout-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [ReactiveFormsModule, RouterLink, EmptyState, FieldError, MoneyPipe],
  templateUrl: './checkout-page.html',
  styleUrl: './checkout-page.css',
})
export class CheckoutPage implements OnInit {
  private readonly orderApi = inject(OrderApi);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly toast = inject(ToastService);
  protected readonly cart = inject(CartService);

  protected readonly submitting = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly form = inject(FormBuilder).nonNullable.group({
    fullName: ['', [Validators.required, Validators.maxLength(MAX_LENGTH)]],
    addressLine: ['', [Validators.required, Validators.maxLength(MAX_LENGTH)]],
    city: ['', [Validators.required, Validators.maxLength(MAX_LENGTH)]],
    postalCode: ['', [Validators.required, Validators.maxLength(MAX_LENGTH)]],
    country: ['', [Validators.required, Validators.maxLength(MAX_LENGTH)]],
    phone: [
      '',
      [
        Validators.required,
        Validators.maxLength(MAX_LENGTH),
        Validators.pattern(/^[+\d][\d\s()-]{5,}$/),
      ],
    ],
  });

  ngOnInit(): void {
    this.form.patchValue({ fullName: this.auth.user()?.fullName ?? '' });
  }

  protected placeOrder(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    this.error.set(null);

    const shippingAddress: Address = this.form.getRawValue();
    const items = this.cart
      .lines()
      .map((line) => ({ productId: line.productId, quantity: line.quantity }));

    this.orderApi.place({ items, shippingAddress }).subscribe({
      next: (order) => {
        this.cart.clear();
        this.toast.success('Thank you! Your order has been placed.');
        void this.router.navigate(['/orders', order.id]);
      },
      error: (error: unknown) => {
        this.error.set(errorMessage(error));
        this.submitting.set(false);
      },
    });
  }
}
