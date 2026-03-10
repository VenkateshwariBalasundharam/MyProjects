import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

export interface Student {
  s_no: number;
  student_id: number;
  student_name: string;
  contact_no: string;
}

@Component({
  selector: 'app-student',
  templateUrl: './student.component.html',
  styleUrls: ['./student.component.css']
})
export class StudentComponent implements OnInit {

  apiUrl = 'https://localhost:5001/api/students'; // change if needed

  students: Student[] = [];

  model: Student = {
    s_no: 0,
    student_id: 0,
    student_name: '',
    contact_no: ''
  };

  constructor(private http: HttpClient) { }

  ngOnInit(): void {
    this.load();
  }

  load() {
    this.http.get<Student[]>(this.apiUrl).subscribe(data => {
      this.students = data;
    });
  }

  save() {
    this.http.post(this.apiUrl, this.model).subscribe(() => {
      this.model = {
        s_no: 0,
        student_id: 0,
        student_name: '',
        contact_no: ''
      };
      this.load();
    });
  }
}
