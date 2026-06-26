import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Venue } from '@models/index';
import { environment } from '@env/environment';

@Injectable({ providedIn: 'root' })
export class VenueService {
  private readonly api = environment.apiUrl;

  constructor(private readonly http: HttpClient) {}

  getAll(): Observable<Venue[]> {
    return this.http.get<Venue[]>(`${this.api}/venues`);
  }
}
