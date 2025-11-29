import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';
import { Appointment } from '../models/appointment.model';

@Injectable({ providedIn: 'root' })
export class AppointmentService {
  private url = `${environment.apiUrl}/appointments`;

  constructor(private http: HttpClient) {}

  getAll(doctorId?: number, date?: string): Observable<any[]> {
    let params = new HttpParams();
    if (doctorId) params = params.set('doctorId', doctorId.toString());
    if (date) params = params.set('date', date);
    return this.http.get<any[]>(this.url, { params });
  }

  getFreeSlots(doctorId: number, dateIso: string): Observable<string[]> {
    const params = new HttpParams().set('doctorId', doctorId.toString()).set('date', dateIso);
    return this.http.get<string[]>(`${this.url}/slots`, { params });
  }

  create(dto: { patientId: number; doctorId: number; appointmentDate: string; startTime: string }): Observable<Appointment> {
    return this.http.post<Appointment>(this.url, dto);
  }
}
