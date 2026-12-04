import { TestBed } from '@angular/core/testing';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Router, provideRouter } from '@angular/router';
import { MarksService } from './marks.service';
import { AuthService } from './auth.service';
import { authInterceptor } from '../interceptors/auth.interceptor';
import { API_URL } from '../api.config';

describe('MarksService with auth interceptor', () => {
  let svc: MarksService;
  let auth: AuthService;
  let http: HttpTestingController;
  let router: Router;
  const anitha = { userId: 3, fullName: 'Anitha', designation: 'Teacher' };
  const unauthorized = { status: 401, statusText: 'Unauthorized' };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([authInterceptor])), provideHttpClientTesting(), provideRouter([])]
    });
    svc = TestBed.inject(MarksService);
    auth = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
    spyOn(router, 'navigate');
    auth.user = anitha;
  });

  afterEach(() => http.verify());

  it('sends no Authorization header because the token travels in an HttpOnly cookie', () => {
    svc.getAll().subscribe();

    const req = http.expectOne(`${API_URL}/marks`);
    expect(req.request.headers.has('Authorization')).toBeFalse();
    req.flush([]);
  });

  it('sends DELETE to the mark URL', () => {
    svc.delete(5).subscribe();

    const req = http.expectOne(`${API_URL}/marks/5`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null, { status: 204, statusText: 'No Content' });
  });

  it('passes a 500 error back without trying to refresh', () => {
    let status = 0;
    svc.getAll().subscribe({ error: e => (status = e.status) });

    http.expectOne(`${API_URL}/marks`).flush('boom', { status: 500, statusText: 'Server Error' });

    expect(status).toBe(500);
  });

  it('on 401 refreshes once and retries the original request', () => {
    let count = 0;
    svc.getAll().subscribe(m => (count = m.length));

    http.expectOne(`${API_URL}/marks`).flush('', unauthorized);
    const refresh = http.expectOne(`${API_URL}/auth/refresh`);
    expect(refresh.request.method).toBe('POST');
    refresh.flush(anitha);
    http.expectOne(`${API_URL}/marks`).flush([{ markId: 1 }, { markId: 2 }]);

    expect(count).toBe(2);
  });

  it('shares a single refresh between requests that fail at the same time', () => {
    let a = 0;
    let b = 0;
    svc.getAll().subscribe(m => (a = m.length));
    svc.getAll().subscribe(m => (b = m.length));

    http.match(`${API_URL}/marks`).forEach(r => r.flush('', unauthorized));
    http.expectOne(`${API_URL}/auth/refresh`).flush(anitha);
    http.match(`${API_URL}/marks`).forEach(r => r.flush([{ markId: 1 }]));

    expect(a).toBe(1);
    expect(b).toBe(1);
  });

  it('ends the session when the refresh itself fails', () => {
    svc.getAll().subscribe({ error: () => {} });

    http.expectOne(`${API_URL}/marks`).flush('', unauthorized);
    http.expectOne(`${API_URL}/auth/refresh`).flush('Session expired', unauthorized);

    expect(auth.user).toBeNull();
    expect(router.navigate).toHaveBeenCalledWith(['/login']);
  });
});