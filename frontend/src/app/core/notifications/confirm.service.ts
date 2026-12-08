import { Injectable } from '@angular/core';

/** Asks the user to confirm destructive actions. Swap the implementation for a custom dialog if you like. */
@Injectable({ providedIn: 'root' })
export class ConfirmService {
  confirm(message: string): boolean {
    return window.confirm(message);
  }
}
