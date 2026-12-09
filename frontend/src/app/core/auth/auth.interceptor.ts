import { inject } from '@angular/core';
import { HttpInterceptorFn } from '@angular/common/http';
import { from, switchMap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from './auth.service';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);

  if (!request.url.startsWith(environment.apiUrl)) {
    return next(request);
  }

  return from(auth.getAccessToken()).pipe(
    switchMap((token) => {
      if (!token) return next(request);

      return next(
        request.clone({
          setHeaders: { Authorization: `Bearer ${token}` }
        })
      );
    })
  );
};
