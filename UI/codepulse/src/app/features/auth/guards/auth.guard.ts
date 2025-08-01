import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { CookieService } from 'ngx-cookie-service';
import { AuthService } from '../services/auth.service';
import { jwtDecode } from 'jwt-decode';

export const authGuard: CanActivateFn = (route, state) => {

  const cookieService = inject(CookieService);
  const authService = inject(AuthService);
  const router = inject(Router);
  const user = authService.getUser();

  //CHECK FOR THE JWT TOKEN
  // GETTING TOKEN
  let token = cookieService.get('Authorization');

  if (token && user) {

      // TOKEN CLEANING???
    token = token.replace('Bearer ', '');
    const decodedToken: any = jwtDecode(token);

    // CHECK IF TOKEN HAS EXPIRED
    const expirationDate = decodedToken.exp * 1000;
    const currentTime = new Date().getTime();

    // TOKEN EXPIRED
    if (expirationDate < currentTime) {
      // LOGOUT
      authService.logOut();

      //returnUrl: state.url:returnUrl: Es el nombre del parámetro de consulta. En la URL, aparecerá como ?returnUrl=.... state.url: Representa la URL que el usuario estaba intentando acceder antes de ser redirigido al login.
      return router.createUrlTree(['/login'], { queryParams: { returnUrl: state.url }  });
    } else {
      // TOKEN IS STILL VALID
      if(user.roles.includes('Writer')){
        return true;
      } else {
        alert('Unauthorized');
        router.navigateByUrl('/')
        return false;
      }
    }

  } else {

    //LOGOUT

    authService.logOut();
    return router.createUrlTree(['/login'], { queryParams: { returnUrl: state.url }  });
  }


  return true;
};
