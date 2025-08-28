import { LoginRequest, LoginResponse } from './../../shared/models/login.model';
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';

// auth.service.ts
@Injectable({ providedIn: 'root' })
export class AuthService {
  private apiUrl = 'https://localhost:7280/Usuario/SpLogin';

  private currentUsernameSubject = new BehaviorSubject<string | null>(this.getUsernameFromStorage());
  currentUsername$ = this.currentUsernameSubject.asObservable();

  private currentUserIdSubject = new BehaviorSubject<number | null>(this.getUserIdFromStorage());
  currentUserId$ = this.currentUserIdSubject.asObservable();

  constructor(private http: HttpClient) { }

  login(credentials: { username: string; password: string }): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(this.apiUrl, credentials).pipe(
      tap(res => {
        if (res.isSuccess && res.token && res.item?.username) {
          this.saveToken(res.token);
          this.saveUsername(res.item.username);
          this.saveUserId(res.item.idUser);

          this.currentUsernameSubject.next(res.item.username);
          this.currentUserIdSubject.next(res.item.idUser);
        }
      })
    );
  }
  crearUser(request: LoginRequest) {
    return this.http.post<LoginRequest>('https://localhost:7280/Usuario/SpCreate', request);
  }

  saveToken(token: string) {
    localStorage.setItem('authToken', token);
  }

  getToken() {
    return localStorage.getItem('authToken');
  }

  saveUsername(username: string) {
    localStorage.setItem('username', username);
  }

  getUsernameFromStorage(): string | null {
    return localStorage.getItem('username');
  }

  saveUserId(idUser: number) {
    localStorage.setItem('idUser', idUser.toString());
  }

  getUserIdFromStorage(): number | null {
    const stored = localStorage.getItem('idUser');
    return stored ? +stored : null;
  }

  logout() {
    localStorage.removeItem('authToken');
    localStorage.removeItem('username');
    localStorage.removeItem('idUser');
    this.currentUsernameSubject.next(null);
    this.currentUserIdSubject.next(null);
  }

  isAuthenticated(): boolean {
    return !!this.getToken();
  }
}
