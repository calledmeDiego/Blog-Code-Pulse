import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { LoginRequest } from '../models/login-request.model';
import { BehaviorSubject, Observable } from 'rxjs';
import { LoginResponse } from '../models/login-response.model';
import { environment } from 'src/environments/environment.development';
import { User } from '../models/user.model';
import { ThisReceiver } from '@angular/compiler';
import { CookieService } from 'ngx-cookie-service';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  // DEFAULT VALUE: UNDEFINIED
  // BehaviorSubject es una clase de RxJS que se usa para manejar y compartir estados de forma reactiva.
  $user = new BehaviorSubject<User|undefined>(undefined)

  constructor(private http: HttpClient, private cookieService: CookieService) { }

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${environment.apiBaseUrl}/api/auth/login`, {
      email: request.email,
      password: request.password
    });
  }

  //AYUDAME AQUI NO ENTIENDO
  setUser(user: User): void {
    // ASIGNA EL PARAMETRO A LA VARIABLE
    this.$user.next(user);

    // LOS GUARDA EN UNA DATABSE LOCAL
    localStorage.setItem('user-email', user.email);

    //join : lista los objetos con comas
    localStorage.setItem('user-roles', user.roles.join(','));

  }

  //AYUDAME AQUI NO ENTIENDO
  user(): Observable<User | undefined> {

    // Esto expone $user como un observable de solo lectura, para que otros componentes puedan observar los cambios, pero no modificarlos directamente.

    return this.$user.asObservable();
  }

  getUser(): User | undefined{
    
    const email = localStorage.getItem('user-email');
    const roles = localStorage.getItem('user-roles');

    if(email && roles)
    {
      const user: User = {
        email: email,
        roles: roles?.split(',')
      }

      return user;
    }

    return undefined;
  }

  logOut(): void {
    localStorage.clear();
    this.cookieService.delete('Authorization', '/');
    this.$user.next(undefined);
  }
}
