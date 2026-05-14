import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';
import { Layout } from './core/layout/layout';

export const routes: Routes = [
  {
    path: 'login',
    loadChildren: () => import('./features/auth/auth.routes'),
  },
  {
    path: '',
    canActivate: [authGuard],
    component: Layout,
    children: [
      {
        path: '',
        loadChildren: () => import('./features/dashboard/dashboard.routes'),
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
    ],
  },
  {
    path: '**',
    redirectTo: '',
  },
];
