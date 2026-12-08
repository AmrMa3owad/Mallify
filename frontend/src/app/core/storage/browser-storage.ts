import { Injectable } from '@angular/core';

/**
 * Typed wrapper around localStorage. Services depend on this instead of the global,
 * which keeps them easy to test and safe when storage is unavailable.
 */
@Injectable({ providedIn: 'root' })
export class BrowserStorage {
  read<T>(key: string): T | null {
    try {
      const raw = localStorage.getItem(key);
      return raw === null ? null : (JSON.parse(raw) as T);
    } catch {
      return null;
    }
  }

  write<T>(key: string, value: T): void {
    try {
      localStorage.setItem(key, JSON.stringify(value));
    } catch {
      // Storage can be full or disabled (private browsing); the app keeps working without it.
    }
  }

  remove(key: string): void {
    try {
      localStorage.removeItem(key);
    } catch {
      // See write().
    }
  }
}
