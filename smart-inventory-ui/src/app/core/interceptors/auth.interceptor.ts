import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';

import { Auth } from '../auth/services/auth';

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const auth = inject(Auth);
  const token = auth.getAccessToken();

  const isAuthEndpoint =
    req.url.includes('/Authorization/login') ||
    req.url.includes('/Authorization/register') ||
    req.url.includes('/Authorization/refresh');

  if (!token || isAuthEndpoint) {
    return next(req);
  }

  const authRequest = req.clone({
    setHeaders: {
      Authorization: `Bearer ${token}`
    }
  });

  return next(authRequest);
};