import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
 
export interface Student2 {
  s_No: number;
  student_id: string;
  student_Name: string;
}
 
@Injectable({
  providedIn: 'root'
})
export class StudentService {
 
  private baseUrl = 'http://localhost:5042/api/students';
 
  constructor(private http: HttpClient) {}
 
  getAll(): Observable<Student2[]> {
    return this.http.get<Student2[]>(this.baseUrl);
  }
 
  insert(s: Student2): Observable<any> {
    return this.http.post(this.baseUrl, s);
  }
 
  update(s: Student2): Observable<any> {
    return this.http.put(this.baseUrl, s);
  }
 
  delete(sno: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${sno}`);
  }
}