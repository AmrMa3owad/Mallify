import { InjectionToken } from '@angular/core';

/**
 * Root URL of the REST API. Defaults to the same origin, which works with the dev-server proxy
 * and when the API serves the built app. Override it in app.config.ts to call a separate host.
 */
export const API_BASE_URL = new InjectionToken<string>('API_BASE_URL', {
  providedIn: 'root',
  factory: () => '/api',
});
