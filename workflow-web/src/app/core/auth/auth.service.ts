import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { AuthUser, LoginRequest, LoginResponse, RegisterRequest } from '@app/core/models/index';
import { environment } from '@env/environment';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  // ─── State (Signals) ────────────────────────────────────────────────────────
  private readonly _currentUser = signal<AuthUser | null>(this.loadStoredUser());
  private readonly _token = signal<string | null>(localStorage.getItem('wf_token'));

  readonly currentUser = this._currentUser.asReadonly();
  readonly token = this._token.asReadonly();
  readonly isAuthenticated = computed(() => this._token() !== null);
  readonly isAdmin = computed(() => this._currentUser()?.role === 'Admin');
  readonly isProjectManager = computed(() =>
    this._currentUser()?.role === 'Admin' ||
    this._currentUser()?.role === 'ProjectManager'
  );

  // ─── Actions ────────────────────────────────────────────────────────────────

  login(request: LoginRequest) {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/auth/login`, request)
      .pipe(
        tap(response => this.storeSession(response))
      );
  }

  register(request: RegisterRequest) {
    return this.http
      .post<{ userId: string; email: string }>(
        `${environment.apiUrl}/auth/register`,
        request
      );
  }

  logout(): void {
    this.clearSession();
    this.router.navigate(['/auth/login']);
  }

  // ─── Helpers ────────────────────────────────────────────────────────────────

  private storeSession(response: LoginResponse): void {
    localStorage.setItem('wf_token', response.token);
    localStorage.setItem('wf_user', JSON.stringify(response.user));
    this._token.set(response.token);
    this._currentUser.set(response.user);
  }

  private clearSession(): void {
    localStorage.removeItem('wf_token');
    localStorage.removeItem('wf_user');
    this._token.set(null);
    this._currentUser.set(null);
  }

  private loadStoredUser(): AuthUser | null {
    const raw = localStorage.getItem('wf_user');
    return raw ? JSON.parse(raw) : null;
  }
}
