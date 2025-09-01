import { Injectable } from '@angular/core';
import{ HttpClient } from '@angular/common/http'; // as we waant to consume web api created in .net core web api
import { Observable } from 'rxjs';
import { Student } from '../Models/Student'; // import student model
// observables will help us in handling asynchronous data streams via Api
// As we want to Consume in Api created in .net core Api Backend


@Injectable({
  providedIn: 'root'
})
export class StudentService {
  
  // adding data from api 
  private apiUrl = 'http://localhost:5188/api/Student';
  constructor(private http: HttpClient) { }

  getStudents(): Observable<Student[]> {
    return this.http.get<Student[]>(this.apiUrl);
  }

  CreateStudent(student: any): Observable<Student> {
    return this.http.post<Student>(this.apiUrl, student);
  }

  updateStudent(student: any): Observable<Student> {
    return this.http.put<Student>(`${this.apiUrl}/${student.Id}`, student);
  }

  deleteStudent(id: number): Observable<Student> {
    return this.http.delete<Student>(`${this.apiUrl}/${id}`);
  }
}
