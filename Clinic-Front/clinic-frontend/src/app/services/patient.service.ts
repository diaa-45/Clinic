import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Patient } from '../models/patient.model';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class PatientService {
  private url = `${environment.apiUrl}/patients`;

  constructor(private http: HttpClient) {}

  create(patient: { name: string; birthDate?: string | null; phone?: string | null; }): Observable<Patient> {
    return this.http.post<Patient>(this.url, patient);
  }

  getAll(): Observable<Patient[]> {
    return this.http.get<Patient[]>(this.url);
  }
}
