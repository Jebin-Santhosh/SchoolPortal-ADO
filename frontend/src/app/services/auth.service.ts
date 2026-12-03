import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { API_URL } from '../api.config';

export interface AuthResponse {
  token: string;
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

  login(email: string, password: string) {
    return this.http
      .post<AuthResponse>(`${API_URL}/auth/login`, { email, password })
      .pipe(tap(r => localStorage.setItem('auth', JSON.stringify(r))));
  }

  register(req: RegisterRequest) {
    return this.http.post<{ userId: number; message: string }>(`${API_URL}/auth/register`, req);
  }

  logout() {
    localStorage.removeItem('auth');
    this.router.navigate(['/login']);
  }

  get user(): AuthResponse | null {
    const s = localStorage.getItem('auth');
    return s ? JSON.parse(s) : null;
  }

  get token() {
    return this.user?.token ?? null;
  }

  get isLoggedIn() {
    return !!this.token;
  }

  get isTeacher() {
    return this.user?.designation === 'Teacher';
  }

    get isAdmin() {
    return this.user?.designation === 'Admin';
  }
}