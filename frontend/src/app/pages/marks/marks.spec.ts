import { TestBed } from '@angular/core/testing';
import { provideHttpClient, HttpErrorResponse } from '@angular/common/http';
import { provideRouter } from '@angular/router';
import { Observable, of, throwError } from 'rxjs';
import { Marks } from './marks';
import { Mark, MarksService } from '../../services/marks.service';

describe('Marks page', () => {
  let api: jasmine.SpyObj<MarksService>;

  const rows: Mark[] = [
    { markId: 1, studentId: 2, studentName: 'Ravi Student', subjectId: 1, subjectName: 'Mathematics', score: 95, enteredBy: 1, updatedAt: '2026-12-03T11:13:00Z' }
  ];

  function setup(role: 'Teacher' | 'Student', load$: Observable<Mark[]> = of(rows)) {
    localStorage.setItem('auth', JSON.stringify({ token: 't', userId: 1, fullName: 'Test User', designation: role }));
    api = jasmine.createSpyObj<MarksService>('MarksService', ['getAll', 'getStudents', 'getSubjects', 'add', 'update', 'delete']);
    api.getAll.and.returnValue(load$);
    api.getStudents.and.returnValue(of([{ userId: 2, fullName: 'Ravi Student' }]));
    api.getSubjects.and.returnValue(of([{ subjectId: 1, subjectName: 'Mathematics' }]));
    TestBed.configureTestingModule({
      imports: [Marks],
      providers: [{ provide: MarksService, useValue: api }, provideHttpClient(), provideRouter([])]
    });
    const f = TestBed.createComponent(Marks);
    f.detectChanges();
    return f;
  }

  afterEach(() => localStorage.clear());

  it('shows Add, Edit and Delete buttons to a Teacher', () => {
    const el: HTMLElement = setup('Teacher').nativeElement;

    expect(el.querySelector('.add-btn')).toBeTruthy();
    expect(el.querySelector('.edit-btn')).toBeTruthy();
    expect(el.querySelector('.delete-btn')).toBeTruthy();
    expect(api.getStudents).toHaveBeenCalled();
  });

  it('shows marks to a Student but no Add, Edit or Delete buttons', () => {
    const el: HTMLElement = setup('Student').nativeElement;

    expect(el.textContent).toContain('Ravi Student');
    expect(el.querySelector('.readonly-note')).toBeTruthy();
    expect(el.querySelector('.add-btn')).toBeNull();
    expect(el.querySelector('.edit-btn')).toBeNull();
    expect(el.querySelector('.delete-btn')).toBeNull();
    expect(api.getStudents).not.toHaveBeenCalled();
  });

  it('shows an error when marks fail to load', () => {
    const f = setup('Student', throwError(() => new HttpErrorResponse({ status: 500 })));
    const el: HTMLElement = f.nativeElement;

    expect(el.querySelector('.error')?.textContent).toContain('Could not load marks');
  });

  it('shows the API message when a duplicate mark is saved', () => {
    const f = setup('Teacher');
    api.add.and.returnValue(throwError(() => new HttpErrorResponse({ status: 409, error: 'This student already has a mark for this subject' })));

    f.componentInstance.openAdd();
    f.componentInstance.form = { studentId: 2, subjectId: 1, score: 80 };
    f.componentInstance.save();
    f.detectChanges();

    expect(f.nativeElement.querySelector('.error')?.textContent).toContain('already has a mark');
  });

  it('deletes after confirmation and reloads the list', () => {
    const f = setup('Teacher');
    spyOn(window, 'confirm').and.returnValue(true);
    api.delete.and.returnValue(of(undefined));

    (f.nativeElement.querySelector('.delete-btn') as HTMLButtonElement).click();

    expect(api.delete).toHaveBeenCalledWith(1);
    expect(api.getAll).toHaveBeenCalledTimes(2);
  });
});