import { Component, OnInit } from '@angular/core';
import { StudentService } from '../services/student.service';
import { Student } from '../models/student';

@Component({
  selector: 'app-student',
  templateUrl: './student.component.html'
})
export class StudentComponent implements OnInit {
  students: Student[] = [];

  form: Student = { s_no: 0, student_id: 0, student_name: '', contact_No: '' };
  editing = false;

  constructor(private svc: StudentService) { }

  ngOnInit(): void {
    this.load();
  }

  load() {
    this.svc.getAll().subscribe((data) => (this.students = data));
  }

  submit() {
    if (!this.form.s_no) return alert('S_no required');

    if (this.editing) {
      this.svc.update(this.form).subscribe(() => {
        this.cancelEdit();
        this.load();
      });
    } else {
      this.svc.add(this.form).subscribe(() => {
        this.resetForm();
        this.load();
      });
    }
  }

  startEdit(s: Student) {
    this.editing = true;
    this.form = { ...s };
  }

  cancelEdit() {
    this.editing = false;
    this.resetForm();
  }

  remove(sno: number) {
    if (!confirm('Delete this record?')) return;
    this.svc.delete(sno).subscribe(() => this.load());
  }

  resetForm() {
    this.form = { s_no: 0, student_id: 0, student_name: '', contact_No: '' };
  }
}
