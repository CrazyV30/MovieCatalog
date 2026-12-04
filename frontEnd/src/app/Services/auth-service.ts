import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../environment';

export interface CurrentUser {
  username: string;
  email?: string;
  role?: string;
}

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  private readonly apiUrl = `${environment.apiUrl}/Auth`; // перевір свій шлях контролера
  private readonly tokenKey = 'jwt_token';

  // Твій сигнал, який вже використовується в хедері та на сторінках
  currentUser = signal<CurrentUser | null>(this.getUserFromStorage());
  
  isAdmin = computed(() => {
    const user = this.currentUser();
    if (!user || !user.role) return false;

    if (Array.isArray(user.role)) {
      return user.role.some((r) => r.toLowerCase() === 'admin');
    }
    return user.role.toLowerCase() === 'admin';
  });

  login(credentials: { email: string; password: string }): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/login`, credentials).pipe(
      tap((response) => {
        // Дістаємо токен незалежно від того, повернувся об'єкт { token: "..." } чи просто рядок
        const token = typeof response === 'string' ? response : response?.token || response?.accessToken;
        
        if (token) {
          localStorage.setItem(this.tokenKey, token);
          const user = this.decodeToken(token);
          this.currentUser.set(user);
        }
      })
    );
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
    this.currentUser.set(null);
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  private getUserFromStorage(): CurrentUser | null {
    const token = this.getToken();
    if (!token) return null;
    return this.decodeToken(token);
  }

  private decodeToken(token: string): CurrentUser | null {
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

      if (payload.exp && Date.now() >= payload.exp * 1000) {
        localStorage.removeItem(this.tokenKey);
        return null;
      }

      const username =
        payload.unique_name ||
        payload.name ||
        payload.UserName ||
        payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] ||
        'Користувач';

      const email =
        payload.email ||
        payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'];

      const role =
        payload.role ||
        payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];

      return { username, email, role };
    } catch (e) {
      console.error('Помилка декодування JWT токена:', e);
      localStorage.removeItem(this.tokenKey);
      return null;
    }
  }
}