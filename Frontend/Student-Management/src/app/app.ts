import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { StudentList } from './Components/student-list/student-list';
import { StudentCreate } from './Components/student-create/student-create';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet,StudentList,StudentCreate],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('Student-Management');
}
