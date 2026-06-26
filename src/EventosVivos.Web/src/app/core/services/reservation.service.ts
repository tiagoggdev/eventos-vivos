import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateReservationRequest, ReservationResponse } from '@models/index';
import { environment } from '@env/environment';

@Injectable({ providedIn: 'root' })
export class ReservationService {
  private readonly api = environment.apiUrl;

  constructor(private readonly http: HttpClient) {}

  create(data: CreateReservationRequest): Observable<ReservationResponse> {
    return this.http.post<ReservationResponse>(`${this.api}/reservations`, data);
  }

  pay(id: number): Observable<ReservationResponse> {
    return this.http.put<ReservationResponse>(`${this.api}/admin/reservations/${id}/pay`, {});
  }

  cancel(id: number): Observable<ReservationResponse> {
    return this.http.put<ReservationResponse>(`${this.api}/reservations/${id}/cancel`, {});
  }

  cancelAdmin(id: number): Observable<ReservationResponse> {
    return this.http.put<ReservationResponse>(`${this.api}/admin/reservations/${id}/cancel`, {});
  }
}
