import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Handover } from '../../models/handover.model';
import { HandoverStatus } from '../../models/enums';

export interface CreateHandoverRequest {
  reportId: number;
  senderId: number;
  senderNote: string;
  acceptorId: number;
  acceptorNote: string;
  status: HandoverStatus;
}

export interface UpdateHandoverRequest {
  id: number;
  acceptorNote: string;
  status: HandoverStatus;
}

@Injectable({ providedIn: 'root' })
export class HandoverService {
  private apiUrl = `${environment.apiUrl}/Handovers`;

  constructor(private http: HttpClient) {}

  private unwrap(data: any): Handover[] {
    if (Array.isArray(data)) return data;
    if (data?.items) return data.items;
    return [];
  }

  getSentByUser(userId: number): Observable<Handover[]> {
    return this.http.get<any>(`${this.apiUrl}/GetSentByUser/${userId}`).pipe(
      map(data => this.unwrap(data))
    );
  }

  getReceivedByUser(userId: number): Observable<Handover[]> {
    return this.http.get<any>(`${this.apiUrl}/GetReceivedByUser/${userId}`).pipe(
      map(data => this.unwrap(data))
    );
  }

  getByReportId(reportId: number): Observable<Handover[]> {
    return this.http.get<any>(`${this.apiUrl}/GetByReportId/${reportId}`).pipe(
      map(data => this.unwrap(data))
    );
  }

  create(request: CreateHandoverRequest): Observable<any> {
    return this.http.post(`${this.apiUrl}/Create`, request);
  }

  update(request: UpdateHandoverRequest): Observable<any> {
    return this.http.put(`${this.apiUrl}/Update`, request);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/Delete/${id}`);
  }
}