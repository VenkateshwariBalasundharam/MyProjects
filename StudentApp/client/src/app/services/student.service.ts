import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Student2 {
  s_No: number;
  student_id: string;
  student_Name: string;
}

@Injectable({ providedIn: 'root' })
export class StudentService {
  private baseUrl = 'http://localhost:5042/api/students';

  constructor(private http: HttpClient) {}

  getAll(): Observable<Student2[]> {
    return this.http.get<Student2[]>(this.baseUrl);
  }
  writeManual(s: Student2): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/manual`, s);
  }
  update(s: Student2): Observable<any> {
    return this.http.put<any>(this.baseUrl, s);
  }
  deleteRow(sno: number): Observable<any> {
    return this.http.delete<any>(`${this.baseUrl}/${sno}`);
  }
  deleteAll(): Observable<any> {
    return this.http.delete<any>(`${this.baseUrl}/delete-all`);
  }
  uploadFile(file: File): Observable<any> {
    const fd = new FormData();
    fd.append('file', file, file.name);
    return this.http.post<any>(`${this.baseUrl}/upload-insert`, fd);
  }
  moveFile(fileName: string): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/move/${encodeURIComponent(fileName)}`, {});
  }
  copyFile(fileName: string): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/copy/${encodeURIComponent(fileName)}`, {});
  }
}