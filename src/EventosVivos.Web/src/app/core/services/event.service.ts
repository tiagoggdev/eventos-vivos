import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { EventResponse, CreateEventRequest, OccupancyReport } from '@models/index';
import { environment } from '@env/environment';

@Injectable({ providedIn: 'root' })
export class EventService {
  private readonly api = environment.apiUrl;

  constructor(private readonly http: HttpClient) {}

  getAll(params?: {
    type?: string; venueId?: number; status?: string;
    startDateFrom?: string; search?: string;
  }): Observable<EventResponse[]> {
    let p = new HttpParams();
    if (params) {
      if (params.type) p = p.set('type', params.type);
      if (params.venueId) p = p.set('venueId', params.venueId);
      if (params.status) p = p.set('status', params.status);
      if (params.startDateFrom) p = p.set('startDateFrom', params.startDateFrom);
      if (params.search) p = p.set('search', params.search);
    }
    return this.http.get<EventResponse[]>(`${this.api}/events`, { params: p });
  }

  getById(id: number): Observable<EventResponse> {
    return this.http.get<EventResponse>(`${this.api}/events/${id}`);
  }

  create(data: CreateEventRequest): Observable<EventResponse> {
    return this.http.post<EventResponse>(`${this.api}/admin/events`, data);
  }

  getReport(id: number): Observable<OccupancyReport> {
    return this.http.get<OccupancyReport>(`${this.api}/admin/events/${id}/report`);
  }

  cancel(id: number): Observable<EventResponse> {
    return this.http.put<EventResponse>(`${this.api}/admin/events/${id}/cancel`, {});
  }
}
