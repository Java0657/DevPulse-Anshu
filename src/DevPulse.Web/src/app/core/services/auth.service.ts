import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, map, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse, AuthResponse } from '../models/portfolio.models';

const TOKEN_KEY = 'devpulse_token';
const USER_KEY = 'devpulse_user';

@Injectable({ providedIn: 'root' })
export class AuthService {
  readonly isAuthenticated = signal(!!sessionStorage.getItem(TOKEN_KEY));

  constructor(
    private readonly http: HttpClient,
    private readonly router: Router
  ) {}

  login(username: string, password: string): Observable<AuthResponse> {
    return this.http
      .post<ApiResponse<AuthResponse>>(`${environment.apiUrl}/auth/login`, { username, password })
      .pipe(
        map(res => res.data),
        tap(data => {
          sessionStorage.setItem(TOKEN_KEY, data.token);
          sessionStorage.setItem(USER_KEY, data.username);
          this.isAuthenticated.set(true);
        })
      );
  }

  logout(): void {
    sessionStorage.removeItem(TOKEN_KEY);
    sessionStorage.removeItem(USER_KEY);
    this.isAuthenticated.set(false);
    this.router.navigate(['/admin/login']);
  }

  getToken(): string | null {
    return sessionStorage.getItem(TOKEN_KEY);
  }

  getUsername(): string {
    return sessionStorage.getItem(USER_KEY) ?? 'Admin';
  }
}
