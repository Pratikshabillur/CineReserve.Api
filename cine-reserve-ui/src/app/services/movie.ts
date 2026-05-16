import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';
import { AuthService } from './auth';

export interface Movie {
  id: string | number;
  title?: string;
  name?: string;
  description?: string;
  summary?: string;
}

@Injectable({
  providedIn: 'root',
})
export class MovieService {
  api = environment.apiUrl;

  constructor(
    private http: HttpClient,
    private auth: AuthService
  ) {}

  getMovies(): Observable<Movie[]> {
    return this.http.get<Movie[]>(`${this.api}/movies`, {
      headers: this.auth.getAuthHeaders()
    });
  }
}
