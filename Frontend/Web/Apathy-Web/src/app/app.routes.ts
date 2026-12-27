import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';
import { LogInComponent } from './features/login/login.component';
import { HomeComponent } from './features/home/home.component';
import { CallbackComponent } from './features/callback/callback.component';

export const routes: Routes = [
  { path: '', component: HomeComponent, canActivate: [authGuard] },
  { path: 'login', component: LogInComponent },
  { path: 'callback', component: CallbackComponent }
];
