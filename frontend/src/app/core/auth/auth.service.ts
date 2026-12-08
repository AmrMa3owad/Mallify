import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { map, Observable, tap } from 'rxjs';
import { API_BASE_URL } from '../api/api-base-url';
import { AuthResponse, DemoAccount, LoginRequest, RegisterRequest, User } from '../models';
import { BrowserStorage } from '../storage/browser-storage';

const SESSION_KEY = 'store.session';

interface Session {
  token: string;
  expiresAtUtc: string;
  user: User;
}

/** Signs users in and out and remembers the session between visits. */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly storage = inject(BrowserStorage);
  private readonly url = `${inject(API_BASE_URL)}/auth`;
  private readonly session = signal<Session | null>(this.restoreSession());

  readonly user = computed(() => this.session()?.user ?? null);
  readonly isSignedIn = computed(() => this.session() !== null);
  readonly isAdmin = computed(() => this.user()?.role === 'Admin');

  get token(): string | null {
    return this.session()?.token ?? null;
  }

  login(request: LoginRequest): Observable<User> {
    return this.http.post<AuthResponse>(`${this.url}/login`, request).pipe(
      tap((response) => this.startSession(response)),
      map((response) => response.user),
    );
  }

  register(request: RegisterRequest): Observable<User> {
    return this.http.post<AuthResponse>(`${this.url}/register`, request).pipe(
      tap((response) => this.startSession(response)),
      map((response) => response.user),
    );
  }

  /** Sample accounts the server is willing to advertise; empty unless enabled in its settings. */
  getDemoAccounts(): Observable<DemoAccount[]> {
    return this.http.get<DemoAccount[]>(`${this.url}/demo-accounts`);
  }

  logout(): void {
    this.session.set(null);
    this.storage.remove(SESSION_KEY);
  }

  private startSession({ token, expiresAtUtc, user }: AuthResponse): void {
    const session: Session = { token, expiresAtUtc, user };
    this.session.set(session);
    this.storage.write(SESSION_KEY, session);
  }

  private restoreSession(): Session | null {
    const session = this.storage.read<Session>(SESSION_KEY);
    if (!session || new Date(session.expiresAtUtc).getTime() <= Date.now()) {
      this.storage.remove(SESSION_KEY);
      return null;
    }
    return session;
  }
}
