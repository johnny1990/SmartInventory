import { Routes } from '@angular/router';
import { authGuard } from './core/auth/guards/auth.guard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/login/login')
        .then(m => m.Login)
  },
  {
  path: '',
  loadComponent: () =>
    import('./layout/components/main-layout/main-layout')
      .then(m => m.MainLayoutComponent),
  canActivate: [authGuard],
  children: [
    {
      path: 'dashboard',
      loadComponent: () =>
        import('./features/dashboard/dashboard')
          .then(m => m.DashboardComponent)
    },
    {
      path: 'products',
      loadComponent: () =>
        import('./features/products/products')
          .then(m => m.Products)
    }
  ]
},
  {
    path: '**',
    redirectTo: 'login'
  }
];