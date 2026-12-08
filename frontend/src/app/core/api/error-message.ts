import { HttpErrorResponse } from '@angular/common/http';

interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

/** Turns any error, including RFC 9457 problem responses from the API, into one readable sentence. */
export function errorMessage(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return 'Something went wrong. Please try again.';
  }

  if (error.status === 0) {
    return 'Cannot reach the server. Check your connection and try again.';
  }

  if (error.status === 429) {
    return 'Too many attempts. Please wait a minute and try again.';
  }

  const problem = (error.error ?? {}) as ProblemDetails;
  const validationErrors = Object.values(problem.errors ?? {}).flat();
  return (
    validationErrors[0] ??
    problem.detail ??
    problem.title ??
    'Something went wrong. Please try again.'
  );
}
