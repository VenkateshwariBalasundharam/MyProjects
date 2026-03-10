import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { StudentService, Student2 } from '../../services/student.service';

@Component({
  selector: 'app-student',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './student.component.html',
  styleUrls: ['./student.component.css']
})
export class StudentComponent implements OnInit {

  selectedFile: File | null = null;
  selectedFileName = '';

  data: Student2[] = [];

  form: Student2 = { s_No: 0, student_id: '', student_Name: '' };

  isEdit = false;

  quickText = '';

  constructor(private api: StudentService) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.api.getAll().subscribe({
      next: (res: Student2[]) => this.data = res ?? [],
      error: (err: HttpErrorResponse) => {
        console.log(err);
        alert(err?.error?.message || 'Load Failed');
      }
    });
  }

  quickAdd(): void {
    const raw = (this.quickText || '').trim();
    if (!raw) {
      alert('Type: S_No,StudentId,StudentName  (ex: 5,105,Kavi)');
      return;
    }

    const parts = raw.split(',').map(x => x.trim());
    if (parts.length < 3) {
      alert('Format: S_No,StudentId,StudentName  (ex: 5,105,Kavi)');
      return;
    }

    const sno = Number(parts[0]);
    if (!Number.isFinite(sno) || sno <= 0) {
      alert('S_No must be number > 0');
      return;
    }

    const s: Student2 = {
      s_No: sno,
      student_id: parts[1],
      student_Name: parts.slice(2).join(',') 
    };

    this.api.writeManual(s).subscribe({
      next: (res: any) => {
        alert(res?.message || 'Inserted');
        this.quickText = '';
        this.loadData();
      },
      error: (err: HttpErrorResponse) => {
        console.log(err);
        alert(err?.error?.message || `Insert Failed (${err.status})`);
      }
    });
  }

  write(): void {
    if (!this.form.s_No || !this.form.student_id || !this.form.student_Name) {
      alert('Fill all fields');
      return;
    }

    this.api.writeManual(this.form).subscribe({
      next: (res: any) => {
        alert(res?.message || 'Inserted');
        this.clear();
        this.loadData();
      },
      error: (err: HttpErrorResponse) => {
        console.log(err);
        alert(err?.error?.message || `Insert Failed (${err.status})`);
      }
    });
  }

  clear(): void {
    this.form = { s_No: 0, student_id: '', student_Name: '' };
  }

  editRow(s: Student2): void {
    this.form = { ...s };
    this.isEdit = true;
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  cancelEdit(): void {
    this.isEdit = false;
    this.clear();
  }

  update(): void {
    if (!this.form.s_No) {
      alert('S_No missing');
      return;
    }

    this.api.update(this.form).subscribe({
      next: (res: any) => {
        alert(res?.message || 'Updated');
        this.cancelEdit();
        this.loadData();
      },
      error: (err: HttpErrorResponse) => {
        console.log(err);
        alert(err?.error?.message || `Update Failed (${err.status})`);
      }
    });
  }

  deleteRow(sno: number): void {
    if (!confirm(`Delete S_No = ${sno}?`)) return;

    this.api.deleteRow(sno).subscribe({
      next: (res: any) => {
        alert(res?.message || 'Deleted');
        this.loadData();
        if (this.isEdit && this.form.s_No === sno) {
          this.cancelEdit();
        }
      },
      error: (err: HttpErrorResponse) => {
        console.log(err);
        alert(err?.error?.message || `Delete Failed (${err.status})`);
      }
    });
  }
  searchText = '';

get filteredData() {
  const t = this.searchText.toLowerCase().trim();

  if (!t) return this.data;

  return this.data.filter(x =>
    (x.student_id ?? '').toLowerCase().includes(t) ||
    (x.student_Name ?? '').toLowerCase().includes(t) ||
    String(x.s_No ?? '').includes(t)
  );
}

  deleteAll(): void {
    this.api.deleteAll().subscribe({
      next: (res: any) => {
        alert(res?.message || 'DB Cleared');
        this.loadData();
        this.cancelEdit();
      },
      error: (err: HttpErrorResponse) => {
        console.log(err);
        alert(err?.error?.message || `Delete Failed (${err.status})`);
      }
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files && input.files.length > 0 ? input.files[0] : null;

    this.selectedFile = file;
    this.selectedFileName = file ? file.name : '';
  }

  upload(fileInput: HTMLInputElement): void {
    if (!this.selectedFile) {
      alert('Select file first');
      return;
    }

    this.api.uploadFile(this.selectedFile).subscribe({
      next: (res: any) => {
        alert(`Inserted Successfully (Count: ${res?.count ?? 0})`);
        this.loadData();
        this.selectedFile = null;
        this.selectedFileName = '';
        fileInput.value = '';
      },
      error: (err: HttpErrorResponse) => {
        console.log(err);
        alert(err?.error?.message || `Insert Failed (${err.status})`);
      }
    });
  }

  move(): void {
    if (!this.selectedFileName) {
      alert('Select file first');
      return;
    }

    this.api.moveFile(this.selectedFileName).subscribe({
      next: (res: any) => alert(res?.message || 'Moved Successfully'),
      error: (err: HttpErrorResponse) => {
        console.log(err);
        alert(err?.error?.message || `Move Failed (${err.status})`);
      }
    });
  }

  copy(): void {
    if (!this.selectedFileName) {
      alert('Select file first');
      return;
    }

    this.api.copyFile(this.selectedFileName).subscribe({
      next: (res: any) => alert(res?.message || 'Copied Successfully'),
      error: (err: HttpErrorResponse) => {
        console.log(err);
        alert(err?.error?.message || `Copy Failed (${err.status})`);
      }
    });
  }
}