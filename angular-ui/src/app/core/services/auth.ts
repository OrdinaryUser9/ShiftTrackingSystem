import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  id: number;
  email: string;
  fullName: string;
  username: string;
  isAuthorized: boolean;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private apiUrl = `${environment.apiUrl}/Auth`;

  constructor(private http: HttpClient) {}

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/Login`, request).pipe(
      tap(response => {
        if (response.isAuthorized) {
          console.log(response);
          sessionStorage.setItem('user', JSON.stringify(response)); 
        }
      })
    );
  }

  logout(): void {
    sessionStorage.removeItem('user');
  }

  isLoggedIn(): boolean {
    return !!sessionStorage.getItem('user');
  }

  getCurrentUser(): LoginResponse | null {
    const raw = sessionStorage.getItem('user');
    return raw ? JSON.parse(raw) : null;
  }

  getCurrentUserId(): number {
    return this.getCurrentUser()?.id ?? 0;
  }

  getUsername(): string {
    const user = this.getCurrentUser();
    return user?.fullName ?? user?.username ?? 'User';
  }
}