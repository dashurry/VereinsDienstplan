import { computed, inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthMember, AuthResponse, LoginRequest, RegisterRequest } from '../../shared/models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);
  private baseUrl = `${environment.apiUrl}/auth`;

  private currentMember = signal<AuthMember | null>(this.loadMember());

  readonly member = this.currentMember.asReadonly();
  readonly isLoggedIn = computed(() => this.currentMember() !== null);
  readonly isAdmin = computed(() => this.currentMember()?.isAdmin ?? false);

  login(request: LoginRequest) {
    return this.http.post<AuthResponse>(`${this.baseUrl}/login`, request).pipe(
      tap(response => this.handleAuth(response)),
    );
  }

  register(request: RegisterRequest) {
    return this.http.post<AuthResponse>(`${this.baseUrl}/register`, request).pipe(
      tap(response => this.handleAuth(response)),
    );
  }

  logout() {
    localStorage.removeItem('access_token');
    localStorage.removeItem('refresh_token');
    localStorage.removeItem('member');
    this.currentMember.set(null);
    this.router.navigate(['/login']);
  }

  private handleAuth(response: AuthResponse) {
    localStorage.setItem('access_token', response.accessToken);
    localStorage.setItem('refresh_token', response.refreshToken);
    localStorage.setItem('member', JSON.stringify(response.member));
    this.currentMember.set(response.member);
  }

  private loadMember(): AuthMember | null {
    const stored = localStorage.getItem('member');
    if (!stored) return null;
    try {
      return JSON.parse(stored);
    } catch {
      return null;
    }
  }
}
