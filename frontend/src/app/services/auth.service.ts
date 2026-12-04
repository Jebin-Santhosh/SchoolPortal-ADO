import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { catchError, of, tap } from 'rxjs';
import { API_URL } from '../api.config';

export interface AuthResponse {
  userId: number;
  fullName: string;
  designation: string;
}

export interface RegisterRequest {
  fullName: string;
  dateOfBirth: string;
  designation: string;
  email: string;
  password: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);
  user: AuthResponse | null = null;

  login(email: string, password: string) {
    return this.http
      .post<AuthResponse>(`${API_URL}/auth/login`, { email, password })
      .pipe(tap(u => (this.user = u)));
  }

  register(req: RegisterRequest) {
    return this.http.post<{ userId: number; message: string }>(`${API_URL}/auth/register`, req);
  }

  refresh() {
    return this.http.post<AuthResponse>(`${API_URL}/auth/refresh`, {}).pipe(tap(u => (this.user = u)));
  }

  restore() {
    return this.http.get<AuthResponse>(`${API_URL}/auth/me`).pipe(
      tap(u => (this.user = u)),
      catchError(() => of(null))
    );
  }

  logout() {
    this.http.post(`${API_URL}/auth/logout`, {}).subscribe({
      next: () => this.endSession(),
      error: () => this.endSession()
    });
  }

  endSession() {
    const was = this.user !== null;
    this.user = null;
    if (was) this.router.navigate(['/login']);
  }

  get isLoggedIn() {
    return this.user !== null;
  }

  get isTeacher() {
    return this.user?.designation === 'Teacher';
  }

  get isAdmin() {
    return this.user?.designation === 'Admin';
  }
}