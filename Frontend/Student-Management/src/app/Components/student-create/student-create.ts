// 
import { Component, NgModule } from '@angular/core';
// import { StudentService } from '../../Services/student.service';
import { FormsModule } from '@angular/forms';
import { StudentService } from '../../services/student';

@Component({
  selector: 'app-student-create',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './student-create.html',
  styleUrls: ['./student-create.css']
})
export class StudentCreate {
  // Component logic here
  student = {
    id: 0,
    name: '',
    email: ''
  };
  constructor(private studentService: StudentService) {}
  createStudent(): void {
    this.studentService.CreateStudent(this.student).subscribe(
      (response) => {
        console.log('Student created successfully:', response);
      },
      (error) => {
        console.error('Error creating student:', error);
      }
    );
  }
}