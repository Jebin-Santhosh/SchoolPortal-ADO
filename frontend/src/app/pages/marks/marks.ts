import { Component, OnInit, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { Mark, MarkForm, MarksService, StudentOption, Subject } from '../../services/marks.service';


@Component({
  selector: 'app-marks',
  imports: [FormsModule, DatePipe, RouterLink],
  templateUrl: './marks.html',
  styleUrl: './marks.css'
})
export class Marks implements OnInit {
  auth = inject(AuthService);
  private api = inject(MarksService);

  marks: Mark[] = [];
  students: StudentOption[] = [];
  subjects: Subject[] = [];
  form: MarkForm = this.blank();
  editingId: number | null = null;
  showForm = false;
  loading = true;
  saving = false;
  error = '';
  message = '';

  ngOnInit() {
    this.load();
    if (this.auth.isTeacher) {
      this.api.getStudents().subscribe(s => (this.students = s));
      this.api.getSubjects().subscribe(s => (this.subjects = s));
    }
  }

  get valid() {
    const f = this.form;
    return f.studentId > 0 && f.subjectId > 0 && f.score !== null && f.score >= 0 && f.score <= 100;
  }

  load() {
    this.loading = true;
    this.api.getAll().subscribe({
      next: m => {
        this.marks = m;
        this.loading = false;
      },
      error: () => {
        this.error = 'Could not load marks';
        this.loading = false;
      }
    });
  }

  openAdd() {
    this.form = this.blank();
    this.editingId = null;
    this.showForm = true;
    this.error = '';
    this.message = '';
  }

  openEdit(m: Mark) {
    this.form = { studentId: m.studentId, subjectId: m.subjectId, score: m.score };
    this.editingId = m.markId;
    this.showForm = true;
    this.error = '';
    this.message = '';
  }

  cancel() {
    this.showForm = false;
    this.editingId = null;
  }

  save() {
    this.saving = true;
    this.error = '';
    const editing = this.editingId;
    const req = editing ? this.api.update(editing, this.form) : this.api.add(this.form);
    req.subscribe({
      next: () => {
        this.message = editing ? 'Mark updated' : 'Mark added';
        this.saving = false;
        this.cancel();
        this.load();
      },
      error: e => {
        this.error = typeof e.error === 'string' ? e.error : 'Save failed';
        this.saving = false;
      }
    });
  }

  remove(m: Mark) {
    if (!confirm(`Delete ${m.subjectName} mark for ${m.studentName}?`)) return;
    this.message = '';
    this.api.delete(m.markId).subscribe({
      next: () => {
        this.message = 'Mark deleted';
        this.load();
      },
      error: () => (this.error = 'Delete failed')
    });
  }

  private blank(): MarkForm {
    return { studentId: 0, subjectId: 0, score: 0 };
  }

  
}