import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  imports: [FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  private auth = inject(AuthService);
  private router = inject(Router);
  email = '';
  password = '';
  error = '';
  loading = false;

  submit() {
    this.error = '';
    this.loading = true;
    this.auth.login(this.email, this.password).subscribe({
      next: r => this.router.navigate([r.designation === 'Admin' ? '/admin' : '/marks']),
      error: e => {
        this.error =
          e.status === 401 ? 'Invalid email or password'
          : e.status === 403 && typeof e.error === 'string' ? e.error
          : 'Cannot reach the server';
        this.loading = false;
      }
    });
  }
}