import { bootstrapApplication } from '@angular/platform-browser';
import { provideHttpClient } from '@angular/common/http';
import { StudentComponent } from './app/components/student/student.component';

bootstrapApplication(StudentComponent, {
  providers: [provideHttpClient()]
}).catch(err => console.error(err));