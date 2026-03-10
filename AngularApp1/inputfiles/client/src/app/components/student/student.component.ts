import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { StudentService, Student2 } from '../../services/student.service';
 
@Component({
  selector: 'app-student',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './student.component.html',
  styleUrls: ['./student.component.css']
})
export class StudentComponent implements OnInit {
 
  students: Student2[] = [];
 
  form: Student2 = {
    s_No: 0,
    student_id: '',
    student_Name: ''
  };
 
  constructor(private service: StudentService) {}
 
  ngOnInit(): void {
    this.loadStudents();
  }
 
  loadStudents() {
    this.service.getAll().subscribe(data => {
      this.students = data;
    });
  }
 
  insert() {
    this.service.insert(this.form).subscribe(() => {
      this.loadStudents();
      this.clear();
    });
  }
 
  update() {
    this.service.update(this.form).subscribe(() => {
      this.loadStudents();
      this.clear();
    });
  }
 
  remove(sno: number) {
    this.service.delete(sno).subscribe(() => {
      this.loadStudents();
    });
  }
 
  edit(s: Student2) {
    this.form = { ...s };
  }
 
  clear() {
    this.form = {
      s_No: 0,
      student_id: '',
      student_Name: ''
    };
  }
}