import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap, throwError } from 'rxjs';
import { environment } from '../environment';

export interface CurrentUser {
  id: string;
  username: string;
  email?: string;
  role?: string | string[];
}

export interface AuthTokensResponse {
  accessToken: string;
  expiresAtUtc?: string;
  refreshToken: string;
  refreshTokenExpiresAtUtc: string; // Перевір точну назву поля з бекенду
}

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  private readonly apiUrl = `${environment.apiUrl}/api/User`;
  private readonly accessTokenKey = 'jwt_token';
  private readonly refreshTokenKey = 'refresh_token';
  private readonly refreshExpKey = 'refresh_token_exp';

  currentUser = signal<CurrentUser | null>(this.getUserFromStorage());

  isAdmin = computed(() => {
    const user = this.currentUser();
    if (!user || !user.role) return false;

    if (Array.isArray(user.role)) {
      return user.role.some((r) => r.toLowerCase() === 'admin');
    }
    return user.role.toLowerCase() === 'admin';
  });

  login(credentials: any): Observable<AuthTokensResponse> {
    return this.http.post<AuthTokensResponse>(`${this.apiUrl}/login`, credentials).pipe(
      tap((response) => this.saveAuthData(response))
    );
  }

  // Запит на оновлення токенів (перевір точний URL та тіло запиту твого бекенду)
  refreshTokens(): Observable<AuthTokensResponse> {
    const refreshToken = this.getRefreshToken();
    const accessToken = this.getToken();

    if (!refreshToken || this.isRefreshTokenExpired()) {
      this.logout();
      return throwError(() => new Error('Refresh token missing or expired'));
    }

    // Якщо твій бекенд приймає тільки { refreshToken } або { accessToken, refreshToken }
    return this.http
      .post<AuthTokensResponse>(`${this.apiUrl}/refresh`, {
        accessToken,
        refreshToken,
      })
      .pipe(tap((response) => this.saveAuthData(response)));
  }

  logout(): void {
    localStorage.removeItem(this.accessTokenKey);
    localStorage.removeItem(this.refreshTokenKey);
    localStorage.removeItem(this.refreshExpKey);
    this.currentUser.set(null);
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return localStorage.getItem(this.accessTokenKey);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(this.refreshTokenKey);
  }

  isRefreshTokenExpired(): boolean {
    const expStr = localStorage.getItem(this.refreshExpKey);
    if (!expStr) return true;

    const expTime = new Date(expStr).getTime();
    return isNaN(expTime) || Date.now() >= expTime;
  }

  private saveAuthData(response: AuthTokensResponse): void {
    if (response?.accessToken) {
      localStorage.setItem(this.accessTokenKey, response.accessToken);
      const user = this.decodeToken(response.accessToken);
      this.currentUser.set(user);
    }

    if (response?.refreshToken) {
      localStorage.setItem(this.refreshTokenKey, response.refreshToken);
    }

    if (response?.refreshTokenExpiresAtUtc) {
      localStorage.setItem(this.refreshExpKey, response.refreshTokenExpiresAtUtc);
    }
  }

  private getUserFromStorage(): CurrentUser | null {
    const token = this.getToken();
    if (!token) return null;

    // Якщо навіть refresh token уже прострочений — одразу чистимо сесію
    if (this.getRefreshToken() && this.isRefreshTokenExpired()) {
      localStorage.removeItem(this.accessTokenKey);
      localStorage.removeItem(this.refreshTokenKey);
      localStorage.removeItem(this.refreshExpKey);
      return null;
    }

    return this.decodeToken(token, true);
  }

  // allowExpiredAccess = true дозволяє залишити дані юзера в UI при старті,
  // доки інтерсептор автоматично не оновить accessToken через refreshToken
  private decodeToken(token: string, allowExpiredAccess = false): CurrentUser | null {
    try {
      const payloadBase64 = token.split('.')[1];
      const base64 = payloadBase64.replace(/-/g, '+').replace(/_/g, '/');
      const jsonPayload = decodeURIComponent(
        atob(base64)
          .split('')
          .map((c) => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
          .join('')
      );

      const payload = JSON.parse(jsonPayload);

      if (!allowExpiredAccess && payload.exp && Date.now() >= payload.exp * 1000) {
        return null;
      }

      const id = String(
        payload.sub ||
          payload.nameid ||
          payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] ||
          ''
      );

      const username =
        payload.unique_name ||
        payload.name ||
        payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] ||
        'Користувач';

      const email =
        payload.email ||
        payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'];

      const role =
        payload.role ||
        payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];

      return { id, username, email, role };
    } catch (e) {
      console.error('Помилка декодування JWT:', e);
      return null;
    }
  }
}