import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Observable, catchError, finalize, shareReplay, switchMap, throwError } from 'rxjs';
import { AuthResponse, AuthService } from '../services/auth.service';

let refreshing$: Observable<AuthResponse> | null = null;

const skip = ['/auth/login', '/auth/register', '/auth/refresh', '/auth/logout'];

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  return next(req).pipe(
    catchError((e: HttpErrorResponse) => {
      if (e.status !== 401 || skip.some(p => req.url.includes(p))) return throwError(() => e);
      refreshing$ ??= auth.refresh().pipe(
        finalize(() => (refreshing$ = null)),
        shareReplay(1)
      );
      return refreshing$.pipe(
        switchMap(() => next(req)),
        catchError(err => {
          auth.endSession();
          return throwError(() => err);
        })
      );
    })
  );
};