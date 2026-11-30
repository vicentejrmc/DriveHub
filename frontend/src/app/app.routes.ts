import { LoginComponent } from './components/login/login';
import { HomeComponent } from './components/home/home';
import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', component: LoginComponent },

  { path: 'home', component: HomeComponent },

  { path: '**', redirectTo: '' },
];
