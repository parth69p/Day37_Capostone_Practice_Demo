import { Component } from '@angular/core';
import { StudentService } from '../../services/student';
import { CommonModule } from '@angular/common';
// import { Student } from '../student-create/student-create';
import { Student } from '../../Models/Student';
@Component({
  selector: 'app-student-list',
  imports: [CommonModule],
  templateUrl: './student-list.html',
  styleUrls: ['./student-list.css']
})
export class StudentList {

  constructor(private studentService: StudentService) { }
  students: Student[] = [];
  ngOnInit() {
    this.studentList();
  }

  studentList() {
    this.studentService.getStudents().subscribe((data) => {
      this.students = data;
    });
  } 

}
