import { Routes } from '@angular/router';

import { Login } from './components/login/login';
import { Register } from './components/register/register';
import { Movies } from './components/movies/movies';
import { Shows } from './components/shows/shows';
import { SeatLayout } from './components/seat-layout/seat-layout';
import { AdminDashboard } from './components/admin-dashboard/admin-dashboard';
import { Bookings } from './components/bookings/bookings';

export const routes: Routes = [
  { path: '', component: Login },
  { path: 'register', component: Register },
  { path: 'movies', component: Movies },
  { path: 'shows', component: Shows },
  { path: 'seats/:id', component: SeatLayout },
  { path: 'bookings', component: Bookings },
  { path: 'admin', component: AdminDashboard }
];
