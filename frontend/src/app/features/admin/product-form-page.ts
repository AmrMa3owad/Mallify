import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  OnInit,
  signal,
} from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { CategoryApi, ProductApi } from '../../core/api/catalog-api';
import { errorMessage } from '../../core/api/error-message';
import { Product, SaveProductRequest } from '../../core/models';
import { ToastService } from '../../core/notifications/toast.service';
import { Icon } from '../../shared/components/icon';
import { ProductImage } from '../../shared/components/product-image';
import { Loading } from '../../shared/components/states';
import { FieldError } from '../../shared/forms/field-error';

/** Creates a product, or edits one when the route has an `:id`. */
@Component({
  selector: 'app-product-form-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [ReactiveFormsModule, RouterLink, Icon, ProductImage, Loading, FieldError],
  templateUrl: './product-form-page.html',
  styleUrl: './product-form-page.css',
})
export class ProductFormPage implements OnInit {
  private readonly productApi = inject(ProductApi);
  private readonly router = inject(Router);
  private readonly toast = inject(ToastService);

  /** Route parameter `:id`; absent when creating a product. */
  readonly id = input<string>();

  protected readonly categories = toSignal(inject(CategoryApi).getAll(), { initialValue: [] });
  protected readonly loading = signal(false);
  protected readonly saving = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly form = inject(FormBuilder).nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(120)]],
    description: ['', [Validators.required, Validators.maxLength(2000)]],
    price: [0, [Validators.required, Validators.min(0.01), Validators.max(1_000_000)]],
    stockQuantity: [0, [Validators.required, Validators.min(0), Validators.max(1_000_000)]],
    categoryId: ['', Validators.required],
    imageUrl: ['', [Validators.maxLength(500), Validators.pattern(/^https?:\/\/\S+$/)]],
    isActive: [true],
  });

  protected readonly preview = toSignal(this.form.valueChanges, {
    initialValue: this.form.getRawValue(),
  });
  protected readonly previewCategory = computed(
    () =>
      this.categories().find((category) => category.id === this.preview().categoryId)?.name ?? '',
  );

  ngOnInit(): void {
    const id = this.id();
    if (id) {
      this.loading.set(true);
      this.productApi.get(id).subscribe({
        next: (product) => {
          this.fill(product);
          this.loading.set(false);
        },
        error: (error: unknown) => {
          this.error.set(errorMessage(error));
          this.loading.set(false);
        },
      });
    }
  }

  protected save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const request: SaveProductRequest = { ...value, imageUrl: value.imageUrl.trim() || null };
    const id = this.id();
    const save$: Observable<Product> = id
      ? this.productApi.update(id, request)
      : this.productApi.create(request);

    this.saving.set(true);
    this.error.set(null);
    save$.subscribe({
      next: (product) => {
        this.toast.success(`${product.name} was saved.`);
        void this.router.navigateByUrl('/admin/products');
      },
      error: (error: unknown) => {
        this.error.set(errorMessage(error));
        this.saving.set(false);
      },
    });
  }

  private fill(product: Product): void {
    this.form.setValue({
      name: product.name,
      description: product.description,
      price: product.price,
      stockQuantity: product.stockQuantity,
      categoryId: product.categoryId,
      imageUrl: product.imageUrl ?? '',
      isActive: product.isActive,
    });
  }
}
