import {
  ChangeDetectionStrategy,
  Component,
  computed,
  DestroyRef,
  inject,
  input,
  OnInit,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, ValidationErrors } from '@angular/forms';

/** Shows the first validation message of a control once the user has interacted with it. */
@Component({
  selector: 'app-field-error',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `@if (message(); as text) {
    <small class="field-error" role="alert">{{ text }}</small>
  }`,
})
export class FieldError implements OnInit {
  private readonly destroyRef = inject(DestroyRef);

  readonly control = input.required<AbstractControl>();
  readonly label = input('This field');

  /** Bumped on every value, status or touch change so the message re-evaluates. */
  private readonly changes = signal(0);

  protected readonly message = computed(() => {
    this.changes();
    const control = this.control();
    return control.touched && control.errors ? describe(control.errors, this.label()) : null;
  });

  ngOnInit(): void {
    this.control()
      .events.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.changes.update((count) => count + 1));
  }
}

function describe(errors: ValidationErrors, label: string): string {
  if (errors['required']) return `${label} is required.`;
  if (errors['email']) return 'Enter a valid email address.';
  if (errors['minlength'])
    return `${label} must be at least ${errors['minlength'].requiredLength} characters.`;
  if (errors['maxlength'])
    return `${label} must be at most ${errors['maxlength'].requiredLength} characters.`;
  if (errors['min']) return `${label} must be at least ${errors['min'].min}.`;
  if (errors['max']) return `${label} must be at most ${errors['max'].max}.`;
  if (errors['pattern']) return `${label} is not in a valid format.`;
  if (errors['mismatch']) return `${label} does not match.`;
  return `${label} is invalid.`;
}
