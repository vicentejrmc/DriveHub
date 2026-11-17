import { LoginComponent } from './components/login/login';
import { Routes } from '@angular/router';

export const routes: Routes = [
  {path: '', component: LoginComponent},

  {path: '**', redirectTo: ''}
];
