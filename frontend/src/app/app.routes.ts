import { LoginComponent } from './components/login/login';
import { HomeComponent } from './components/home/home';
import { Routes } from '@angular/router';
import { authGuard } from './guards/auth-guard';

export const routes: Routes = [
  { path: '', component: LoginComponent },

  { path: 'home', component: HomeComponent, canActivate: [authGuard] },

  { path: '**', redirectTo: '' },
];
