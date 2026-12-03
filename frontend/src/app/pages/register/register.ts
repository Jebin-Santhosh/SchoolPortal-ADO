import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService, RegisterRequest } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  imports: [FormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register {
  private auth = inject(AuthService);
  private router = inject(Router);
  form: RegisterRequest = { fullName: '', dateOfBirth: '', designation: 'Student', email: '', password: '' };
  error = '';
  success = '';
  loading = false;

  submit() {
    this.error = '';
    this.loading = true;
    this.auth.register(this.form).subscribe({
      next: r => {
        this.success = r.message;
        setTimeout(() => this.router.navigate(['/login']), this.form.designation === 'Teacher' ? 3500 : 1200);
      },
      error: e => {
        this.error = typeof e.error === 'string' ? e.error : 'Registration failed';
        this.loading = false;
      }
    });
  }
}