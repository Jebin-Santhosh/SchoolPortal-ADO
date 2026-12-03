import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Router, provideRouter } from '@angular/router';
import { AuthService } from './auth.service';
import { API_URL } from '../api.config';

describe('AuthService', () => {
  let svc: AuthService;
  let http: HttpTestingController;
  let router: Router;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])]
    });
    svc = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
    spyOn(router, 'navigate');
  });

  afterEach(() => {
    http.verify();
    localStorage.clear();
  });

  it('stores the session after a successful login', () => {
    svc.login('anitha@school.com', 'teach123').subscribe();

    const req = http.expectOne(`${API_URL}/auth/login`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ email: 'anitha@school.com', password: 'teach123' });
    req.flush({ token: 'a.b.c', userId: 3, fullName: 'Anitha Teacher', designation: 'Teacher' });

    expect(svc.token).toBe('a.b.c');
    expect(svc.isTeacher).toBeTrue();
  });

  it('stores nothing when login fails with 401', () => {
    let status = 0;
    svc.login('anitha@school.com', 'wrong').subscribe({ error: e => (status = e.status) });

    http.expectOne(`${API_URL}/auth/login`).flush('Invalid email or password', { status: 401, statusText: 'Unauthorized' });

    expect(status).toBe(401);
    expect(svc.isLoggedIn).toBeFalse();
  });

  it('treats a Student as logged in but not a teacher', () => {
    localStorage.setItem('auth', JSON.stringify({ token: 't', userId: 4, fullName: 'Ravi', designation: 'Student' }));

    expect(svc.isLoggedIn).toBeTrue();
    expect(svc.isTeacher).toBeFalse();
  });

  it('logout clears the session and goes to the login page', () => {
    localStorage.setItem('auth', JSON.stringify({ token: 't', userId: 3, fullName: 'Anitha', designation: 'Teacher' }));

    svc.logout();

    expect(svc.user).toBeNull();
    expect(router.navigate).toHaveBeenCalledWith(['/login']);
  });
});