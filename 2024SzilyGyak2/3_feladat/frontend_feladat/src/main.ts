import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { AppComponent } from './app/app'; // <-- Itt írd át AppComponent-re

bootstrapApplication(AppComponent, appConfig) // <-- És itt is AppComponent-re
  .catch((err) => console.error(err));