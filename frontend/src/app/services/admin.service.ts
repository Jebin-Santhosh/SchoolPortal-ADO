import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { API_URL } from '../api.config';

export interface PendingTeacher {
  userId: number;
  fullName: string;
  email: string;
  dateOfBirth: string;
  createdAt: string;
}

@Injectable({ providedIn: 'root' })
export class AdminService {
  private http = inject(HttpClient);
  private url = `${API_URL}/admin`;

  getPending() {
    return this.http.get<PendingTeacher[]>(`${this.url}/pending-teachers`);
  }

  approve(id: number) {
    return this.http.put<void>(`${this.url}/teachers/${id}/approve`, {});
  }

  reject(id: number) {
    return this.http.put<void>(`${this.url}/teachers/${id}/reject`, {});
  }
}