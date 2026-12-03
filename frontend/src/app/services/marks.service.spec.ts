import { TestBed } from '@angular/core/testing';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Router, provideRouter } from '@angular/router';
import { MarksService } from './marks.service';
import { authInterceptor } from '../interceptors/auth.interceptor';
import { API_URL } from '../api.config';

describe('MarksService with JWT interceptor', () => {
  let svc: MarksService;
  let http: HttpTestingController;
  let router: Router;

  beforeEach(() => {
    localStorage.setItem('auth', JSON.stringify({ token: 'jwt-123', userId: 3, fullName: 'Anitha', designation: 'Teacher' }));
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([authInterceptor])), provideHttpClientTesting(), provideRouter([])]
    });
    svc = TestBed.inject(MarksService);
    http = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
    spyOn(router, 'navigate');
  });

  afterEach(() => {
    http.verify();
    localStorage.clear();
  });

  it('loads marks and attaches the JWT as a Bearer token', () => {
    let count = 0;
    svc.getAll().subscribe(m => (count = m.length));

    const req = http.expectOne(`${API_URL}/marks`);
    expect(req.request.method).toBe('GET');
    expect(req.request.headers.get('Authorization')).toBe('Bearer jwt-123');
    req.flush([{ markId: 1 }, { markId: 2 }]);

    expect(count).toBe(2);
  });

  it('sends DELETE to the mark URL', () => {
    svc.delete(5).subscribe();

    const req = http.expectOne(`${API_URL}/marks/5`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null, { status: 204, statusText: 'No Content' });
  });

  it('passes a 500 server error back to the caller', () => {
    let status = 0;
    svc.getAll().subscribe({ error: e => (status = e.status) });

    http.expectOne(`${API_URL}/marks`).flush('boom', { status: 500, statusText: 'Server Error' });

    expect(status).toBe(500);
  });

  it('logs the user out when the API returns 401 (expired token)', () => {
    svc.getAll().subscribe({ error: () => {} });

    http.expectOne(`${API_URL}/marks`).flush('', { status: 401, statusText: 'Unauthorized' });

    expect(localStorage.getItem('auth')).toBeNull();
    expect(router.navigate).toHaveBeenCalledWith(['/login']);
  });
});