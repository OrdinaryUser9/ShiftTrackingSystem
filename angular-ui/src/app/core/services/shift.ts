import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Shift, GetShiftListResponse } from '../../models/shift.model';

@Injectable({ providedIn: 'root' })
export class ShiftService {
  private apiUrl = `${environment.apiUrl}/Shifts`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Shift[]> {
    return this.http.get<GetShiftListResponse>(`${this.apiUrl}/GetAll`).pipe(
      map(res => res.items)
    );
  }

  // Detects morning (8:00-20:00) or night (20:00-8:00) shift
  // with 30 minute margin on each side
  detectShiftId(shifts: Shift[]): number {
    const now = new Date();
    const currentMinutes = now.getHours() * 60 + now.getMinutes();
    const margin = 30;

    const morningStart = 8  * 60 - margin; // 450
    const morningEnd   = 20 * 60 + margin; // 1230

    const isMorning = currentMinutes >= morningStart && currentMinutes < morningEnd;
    const targetName = isMorning ? 'Morning' : 'Night';

    const match = shifts.find(s =>
        s.name.toLowerCase().includes(targetName.toLowerCase())
    );

    if (match) return match.id;
    return isMorning ? 1004 : 1005;
    }
}