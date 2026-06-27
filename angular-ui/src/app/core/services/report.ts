import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Report, GetReportListResponse, CreateReportRequest } from '../../models/report.model';

export interface UpdateReportRequest {
  id: number;
  note: string;
  status: number;
  shiftId: number;
}

@Injectable({ providedIn: 'root' })
export class ReportService {
  private apiUrl = `${environment.apiUrl}/Reports`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Report[]> {
    return this.http.get<GetReportListResponse>(`${this.apiUrl}/GetAll`).pipe(
      map(res => res.items)
    );
  }

  getById(id: number): Observable<Report> {
    return this.http.get<Report>(`${this.apiUrl}/GetById/${id}`);
  }

  getByCreatorId(creatorId: number): Observable<Report[]> {
  return this.http.get<Report[]>(`${this.apiUrl}/GetByCreatorId/${creatorId}`);
  }

  create(report: CreateReportRequest): Observable<any> {
    // Controller accepts [FromBody] Report entity directly
    return this.http.post(`${this.apiUrl}/Create`, report);
  }

  update(request: { id: number; note: string; status: number }): Observable<any> {
  return this.http.put(`${this.apiUrl}/Update`, request);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/Delete/${id}`);
  }
}