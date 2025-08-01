import { Injectable } from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor
} from '@angular/common/http';
import { Observable } from 'rxjs';
import { CookieService } from 'ngx-cookie-service';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {

  constructor(private cookieService: CookieService) {}

  intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {

    if(this.shouldInterceptRequeste(request)){

      const authRequest = request.clone({
        setHeaders: {
          'Authorization' : this.cookieService.get('Authorization')
        }
      });
      // MANDAR EL JWT
    return next.handle(authRequest);


    }

    // MANDAR LA REQUEST NORMAL
    return next.handle(request);
  }

  // COMPROBACION DE LA SOLICITUD DE URL Y PALABRA CLAVE
  private shouldInterceptRequeste(request: HttpRequest<any>): boolean {
    return request.urlWithParams.indexOf('addAuth=true',0) > -1? true: false;
  }
}
