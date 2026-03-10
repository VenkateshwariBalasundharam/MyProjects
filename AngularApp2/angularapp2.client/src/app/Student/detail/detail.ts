import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';

interface Student {
  s_No: number;
  student_id: string;
  student_Name: string;
}

@Component({
  selector: 'app-detail',
  templateUrl: './detail.html',
  styleUrls: ['./detail.css']
})
export class DetailComponent {
  selectedFile: File | null = null;
  uploadedFileName = '';

  students: Student[] = [];
  form: Student = { s_No: 0, student_id: '', student_Name: '' };

  message = '';
  error = '';

  constructor(private http: HttpClient) {
    this.loadStudents();
  }

  onFileChange(event: any) {
    this.selectedFile = event.target.files?.[0] ?? null;
    this.message = '';
    this.error = '';
  }

  uploadFile() {
    if (!this.selectedFile) {
      this.error = 'Please select a CSV file';
      return;
    }

    const fd = new FormData();
    fd.append('file', this.selectedFile);

    this.http.post<any>('/api/files/upload', fd).subscribe({
      next: (res) => {
        this.uploadedFileName = res.fileName;
        this.message = `Uploaded: ${this.uploadedFileName}`;
        this.error = '';
      },
      error: () => {
        this.error = 'Upload failed';
        this.message = '';
      }
    });
  }

  processFile() {
    if (!this.uploadedFileName) {
      this.error = 'Upload file first';
      return;
    }

    this.http.post<any>(`/api/files/process?fileName=${encodeURIComponent(this.uploadedFileName)}`, {}).subscribe({
      next: (res) => {
        this.message = `Status: ${res.status} | Inserted: ${res.insertedCount}`;
        this.error = res.status === 'Error' ? (res.errors?.[0] ?? 'Processing error') : '';
        this.loadStudents();
      },
      error: () => {
        this.error = 'Process failed';
        this.message = '';
      }
    });
  }

  loadStudents() {
    this.http.get<Student[]>('/api/students').subscribe({
      next: (data) => (this.students = data),
      error: () => (this.error = 'Failed to load students')
    });
  }

  addStudent() {
    if (!this.form.s_No || !this.form.student_id || !this.form.student_Name) {
      this.error = 'All fields are required';
      return;
    }

    this.http.post('/api/students', this.form).subscribe({
      next: () => {
        this.form = { s_No: 0, student_id: '', student_Name: '' };
        this.loadStudents();
        this.message = 'Student added';
        this.error = '';
      },
      error: () => {
        this.error = 'Insert failed';
        this.message = '';
      }
    });
  }

  deleteStudent(sno: number) {
    if (!confirm('Delete this record?')) return;

    this.http.delete(`/api/students/${sno}`).subscribe({
      next: () => {
        this.loadStudents();
        this.message = 'Deleted';
        this.error = '';
      },
      error: () => {
        this.error = 'Delete failed';
        this.message = '';
      }
    });
  }
}
