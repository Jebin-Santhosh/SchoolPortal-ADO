import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { API_URL } from '../api.config';

export interface Mark {
  markId: number;
  studentId: number;
  studentName: string;
  subjectId: number;
  subjectName: string;
  score: number;
  enteredBy: number;
  updatedAt: string;
}

export interface MarkForm {
  studentId: number;
  subjectId: number;
  score: number;
}

export interface Subject {
  subjectId: number;
  subjectName: string;
}

export interface StudentOption {
  userId: number;
  fullName: string;
}

@Injectable({ providedIn: 'root' })
export class MarksService {
  private http = inject(HttpClient);
  private url = `${API_URL}/marks`;

  getAll() {
    return this.http.get<Mark[]>(this.url);
  }

  add(f: MarkForm) {
    return this.http.post<Mark>(this.url, f);
  }

  update(id: number, f: MarkForm) {
    return this.http.put<Mark>(`${this.url}/${id}`, f);
  }

  delete(id: number) {
    return this.http.delete<void>(`${this.url}/${id}`);
  }

  getSubjects() {
    return this.http.get<Subject[]>(`${API_URL}/lookups/subjects`);
  }

  getStudents() {
    return this.http.get<StudentOption[]>(`${API_URL}/lookups/students`);
  }
}