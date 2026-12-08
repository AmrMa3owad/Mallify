import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { EmptyState } from '../../shared/components/states';

@Component({
  selector: 'app-not-found-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, EmptyState],
  template: `
    <app-empty-state
      icon="search"
      title="Page not found"
      message="The page you're looking for doesn't exist or has moved."
    >
      <a routerLink="/" class="btn btn-primary">Back to home</a>
    </app-empty-state>
  `,
})
export class NotFoundPage {}
