import { Injectable } from '@angular/core';
import { HttpRequest, HttpHandler, HttpEvent, HttpInterceptor } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    if (sessionStorage.getItem('access_token') != null) {
      const clonedRequest = request.clone({
        headers: request.headers.set('Authorization', 'Bearer ' + sessionStorage.getItem('access_token'))
      });
      return next.handle(clonedRequest).pipe(
        tap(
          () => {
            console.log('success');
          },
          err => {
            switch(err.status) {
              case 400: {
                console.log('bad request');
                break;
              }
              case 401: {
                console.log('unauthorized');
                break;
              }
              case 403: {
                console.log('forbidden');
                break;
              }
              case 404: {
                console.log('not found');
                break;
              }
              default: {
                console.log(err);
                break;
              }
            }
          }
        )
      );
    } else return next.handle(request.clone());
  }
}