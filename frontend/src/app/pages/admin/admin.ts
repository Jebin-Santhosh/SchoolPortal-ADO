import { Component, OnInit, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { AdminService, PendingTeacher } from '../../services/admin.service';

@Component({
  selector: 'app-admin',
  imports: [DatePipe, RouterLink],
  templateUrl: './admin.html',
  styleUrl: './admin.css'
})
export class Admin implements OnInit {
  auth = inject(AuthService);
  private api = inject(AdminService);

  teachers: PendingTeacher[] = [];
  loading = true;
  error = '';
  message = '';

  ngOnInit() {
    this.load();
  }

  load() {
    this.loading = true;
    this.api.getPending().subscribe({
      next: t => {
        this.teachers = t;
        this.loading = false;
      },
      error: () => {
        this.error = 'Could not load pending teachers';
        this.loading = false;
      }
    });
  }

  decide(t: PendingTeacher, approve: boolean) {
    this.message = '';
    this.error = '';
    (approve ? this.api.approve(t.userId) : this.api.reject(t.userId)).subscribe({
      next: () => {
        this.message = `${t.fullName} ${approve ? 'approved' : 'rejected'}`;
        this.load();
      },
      error: () => (this.error = 'Action failed')
    });
  }
}