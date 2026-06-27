import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Visitor, GetVisitorListResponse } from '../../models/visitor.model';

@Injectable({ providedIn: 'root' })
export class VisitorService {
  private apiUrl = `${environment.apiUrl}/Visitors`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Visitor[]> {
    return this.http.get<GetVisitorListResponse>(`${this.apiUrl}/GetAll`).pipe(
      map(res => res.items)
    );
  }

  create(visitor: Omit<Visitor, 'id'>): Observable<any> {
    return this.http.post(`${this.apiUrl}/Create`, visitor);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/Delete/${id}`);
  }
}