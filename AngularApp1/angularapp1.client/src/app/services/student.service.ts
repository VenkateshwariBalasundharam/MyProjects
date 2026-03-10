import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Student } from '../models/student';

@Injectable({ providedIn: 'root' })
export class StudentService {
  private api = '/api/students';

  constructor(private http: HttpClient) { }

  getAll(): Observable<Student[]> {
    return this.http.get<Student[]>(this.api);
  }

  add(s: Student) {
    return this.http.post(this.api, s);
  }

  update(s: Student) {
    return this.http.put(`${this.api}/${s.s_no}`, s);
  }

  delete(sno: number) {
    return this.http.delete(`${this.api}/${sno}`);
  }
}
