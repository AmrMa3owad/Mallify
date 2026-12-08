import { computed, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import {
  ActivatedRouteSnapshot,
  provideRouter,
  Router,
  RouterStateSnapshot,
  UrlTree,
} from '@angular/router';
import { adminGuard, signedInGuard } from './auth.guards';
import { AuthService } from './auth.service';

function setup(role: 'Customer' | 'Admin' | null) {
  const user = signal(role ? { role } : null);
  TestBed.configureTestingModule({
    providers: [
      provideRouter([]),
      {
        provide: AuthService,
        useValue: {
          isSignedIn: computed(() => user() !== null),
          isAdmin: computed(() => user()?.role === 'Admin'),
        },
      },
    ],
  });
}

function run(guard: typeof adminGuard, url = '/admin') {
  return TestBed.runInInjectionContext(() =>
    guard({} as ActivatedRouteSnapshot, { url } as RouterStateSnapshot),
  );
}

describe('route guards', () => {
  it('sends guests to sign in and remembers where they were going', () => {
    setup(null);
    const result = run(signedInGuard, '/checkout') as UrlTree;

    expect(TestBed.inject(Router).serializeUrl(result)).toBe('/login?returnUrl=%2Fcheckout');
  });

  it('lets signed-in users through', () => {
    setup('Customer');
    expect(run(signedInGuard)).toBe(true);
  });

  it('keeps customers out of the admin area', () => {
    setup('Customer');
    const result = run(adminGuard) as UrlTree;

    expect(TestBed.inject(Router).serializeUrl(result)).toBe('/');
  });

  it('lets administrators in', () => {
    setup('Admin');
    expect(run(adminGuard)).toBe(true);
  });
});
