import { Routes } from '@angular/router';
import { Login } from './pages/login/login';
import { Register } from './pages/register/register';
import { Marks } from './pages/marks/marks';
import { authGuard } from './guards/auth.guard';
import { Admin } from './pages/admin/admin';
import { adminGuard } from './guards/admin.guard';

export const routes: Routes = [
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  { path: 'marks', component: Marks, canActivate: [authGuard] },
  { path: 'admin', component: Admin, canActivate: [authGuard, adminGuard] },
  { path: '', redirectTo: 'marks', pathMatch: 'full' },
  { path: '**', redirectTo: 'marks' },
];