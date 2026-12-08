import { HttpErrorResponse } from '@angular/common/http';
import { errorMessage } from './error-message';

describe('errorMessage', () => {
  it('prefers the first validation error', () => {
    const error = new HttpErrorResponse({
      status: 400,
      error: { title: 'Validation failed', errors: { Email: ['Email is invalid.'] } },
    });

    expect(errorMessage(error)).toBe('Email is invalid.');
  });

  it('uses the problem detail when there are no field errors', () => {
    const error = new HttpErrorResponse({
      status: 409,
      error: { title: 'Conflict.', detail: 'Name taken.' },
    });

    expect(errorMessage(error)).toBe('Name taken.');
  });

  it('explains when the server cannot be reached', () => {
    expect(errorMessage(new HttpErrorResponse({ status: 0 }))).toContain('Cannot reach the server');
  });

  it('falls back to a generic message for unknown errors', () => {
    expect(errorMessage(new Error('boom'))).toBe('Something went wrong. Please try again.');
  });
});
