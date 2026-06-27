import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth-guard';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/login/login').then(m => m.LoginComponent)
  },
  {
    path: 'reports',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/reports/report-list/report-list').then(m => m.ReportListComponent)
  },
  {
    path: 'reports/create',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/reports/report-create/report-create').then(m => m.ReportCreateComponent)
  },
  {
    path: 'reports/edit/:id',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/reports/report-edit/report-edit').then(m => m.ReportEditComponent)
  },
  {
    path: 'handovers',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/handovers/handover-list/handover-list').then(m => m.HandoverListComponent)
  },
  {
    path: 'handovers/send/:reportId',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/handovers/handover-send/handover-send').then(m => m.HandoverSendComponent)
  },
  { path: '**', redirectTo: 'login' }
];