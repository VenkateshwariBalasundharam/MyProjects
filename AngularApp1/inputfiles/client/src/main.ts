import { bootstrapApplication } from '@angular/platform-browser';

import { appConfig } from './app/app.config';

import { StudentComponent } from './app/components/student/student.component';
 
bootstrapApplication(StudentComponent, appConfig)

  .catch(err=>console.error(err));
 