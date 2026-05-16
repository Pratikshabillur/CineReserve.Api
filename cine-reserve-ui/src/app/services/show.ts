import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';
import { AuthService } from './auth';

export interface Show {
  id: string | number;
  movieId?: string | number;
  startTime?: string;
  basePrice?: number;
  movie?: {
    title?: string;
  };
}

@Injectable({
  providedIn: 'root',
})
export class ShowService {
  api = environment.apiUrl;

  constructor(
    private http: HttpClient,
    private auth: AuthService
  ) {}

  getShows(): Observable<Show[]> {
    return this.http.get<Show[]>(`${this.api}/shows`, {
      headers: this.auth.getAuthHeaders()
    });
  }

  getShow(id: string | number): Observable<Show> {
    return this.http.get<Show>(`${this.api}/shows/${id}`, {
      headers: this.auth.getAuthHeaders()
    });
  }
}
