import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadChildren: () => import('./features/dashboard/dashboard.routes'),
  },
  {
    path: 'login',
    loadChildren: () => import('./features/auth/auth.routes'),
  },
  {
    path: 'members',
    loadChildren: () => import('./features/members/members.routes'),
  },
  {
    path: 'periods',
    loadChildren: () => import('./features/periods/periods.routes'),
  },
  {
    path: 'shifts',
    loadChildren: () => import('./features/shifts/shifts.routes'),
  },
  {
    path: '**',
    redirectTo: '',
  },
];
