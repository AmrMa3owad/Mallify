import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { CategoryApi } from '../../core/api/catalog-api';
import { errorMessage } from '../../core/api/error-message';
import { Category } from '../../core/models';
import { ConfirmService } from '../../core/notifications/confirm.service';
import { ToastService } from '../../core/notifications/toast.service';
import { createLoader } from '../../core/state/load-state';
import { Icon } from '../../shared/components/icon';
import { ErrorState, Loading } from '../../shared/components/states';
import { FieldError } from '../../shared/forms/field-error';

@Component({
  selector: 'app-categories-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [ReactiveFormsModule, RouterLink, Icon, ErrorState, Loading, FieldError],
  templateUrl: './categories-page.html',
  styleUrl: './admin.css',
})
export class CategoriesPage {
  private readonly categoryApi = inject(CategoryApi);
  private readonly toast = inject(ToastService);
  private readonly confirmService = inject(ConfirmService);

  protected readonly categories = createLoader(
    () => null,
    () => this.categoryApi.getAll(),
  );
  /** The category being edited, or null when the form creates a new one. */
  protected readonly editing = signal<Category | null>(null);
  protected readonly saving = signal(false);

  protected readonly form = inject(FormBuilder).nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(80)]],
    description: ['', Validators.maxLength(500)],
  });

  protected edit(category: Category): void {
    this.editing.set(category);
    this.form.setValue({ name: category.name, description: category.description ?? '' });
  }

  protected resetForm(): void {
    this.editing.set(null);
    this.form.reset();
  }

  protected save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { name, description } = this.form.getRawValue();
    const request = { name, description: description.trim() || null };
    const editing = this.editing();
    const save$: Observable<Category> = editing
      ? this.categoryApi.update(editing.id, request)
      : this.categoryApi.create(request);

    this.saving.set(true);
    save$.subscribe({
      next: (category) => {
        this.toast.success(`${category.name} was saved.`);
        this.saving.set(false);
        this.resetForm();
        this.categories.reload();
      },
      error: (error: unknown) => {
        this.toast.error(errorMessage(error));
        this.saving.set(false);
      },
    });
  }

  protected delete(category: Category): void {
    if (!this.confirmService.confirm(`Delete the "${category.name}" category?`)) {
      return;
    }

    this.categoryApi.delete(category.id).subscribe({
      next: () => {
        this.toast.success(`${category.name} was deleted.`);
        if (this.editing()?.id === category.id) {
          this.resetForm();
        }
        this.categories.reload();
      },
      error: (error: unknown) => this.toast.error(errorMessage(error)),
    });
  }
}
