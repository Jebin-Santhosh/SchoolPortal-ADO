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
  const anitha = { userId: 3, fullName: 'Anitha Teacher', designation: 'Teacher' };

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

  afterEach(() => http.verify());

  it('keeps the user in memory after login and never touches browser storage', () => {
    svc.login('anitha@school.com', 'teach123').subscribe();

    const req = http.expectOne(`${API_URL}/auth/login`);
    expect(req.request.method).toBe('POST');
    req.flush(anitha);

    expect(svc.user).toEqual(anitha);
    expect(svc.isTeacher).toBeTrue();
    expect(localStorage.length).toBe(0);
    expect(sessionStorage.length).toBe(0);
  });

  it('stays logged out when login fails with 401', () => {
    let status = 0;
    svc.login('anitha@school.com', 'wrong').subscribe({ error: e => (status = e.status) });

    http.expectOne(`${API_URL}/auth/login`).flush('Invalid email or password', { status: 401, statusText: 'Unauthorized' });

    expect(status).toBe(401);
    expect(svc.isLoggedIn).toBeFalse();
  });

  it('restores the session from /auth/me on page load', () => {
    svc.restore().subscribe();

    http.expectOne(`${API_URL}/auth/me`).flush(anitha);

    expect(svc.user).toEqual(anitha);
  });

  it('treats a failed restore as logged out instead of throwing', () => {
    let result: unknown = 'not-set';
    svc.restore().subscribe(r => (result = r));

    http.expectOne(`${API_URL}/auth/me`).flush('', { status: 401, statusText: 'Unauthorized' });

    expect(result).toBeNull();
    expect(svc.isLoggedIn).toBeFalse();
  });

  it('logout calls the API, clears the user and goes to login', () => {
    svc.user = anitha;

    svc.logout();
    const req = http.expectOne(`${API_URL}/auth/logout`);
    expect(req.request.method).toBe('POST');
    req.flush(null, { status: 204, statusText: 'No Content' });

    expect(svc.user).toBeNull();
    expect(router.navigate).toHaveBeenCalledWith(['/login']);
  });

  it('knows each role', () => {
    svc.user = { userId: 9, fullName: 'Admin', designation: 'Admin' };
    expect(svc.isAdmin).toBeTrue();
    expect(svc.isTeacher).toBeFalse();

    svc.user = { userId: 4, fullName: 'Ravi', designation: 'Student' };
    expect(svc.isAdmin).toBeFalse();
    expect(svc.isTeacher).toBeFalse();
    expect(svc.isLoggedIn).toBeTrue();
  });
});