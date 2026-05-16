import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable } from 'rxjs';
import { AuthService } from './auth';

@Injectable({
  providedIn: 'root',
})
export class BookingService {
  api = environment.apiUrl;

  constructor(
    private http: HttpClient,
    private auth: AuthService
  ) {}

  getSeats(showId: string | number): Observable<any> {
    return this.http.get<any>(`${this.api}/shows/${showId}/seats`, {
      headers: this.auth.getAuthHeaders()
    });
  }

  bookSeats(showId: string | number, seats: any[]): Observable<any> {
    return this.http.post(
      `${this.api}/bookings`,
      {
        showtimeId: showId,
        seats: seats.map((seat: any) => ({
          rowNumber: seat.row,
          seatNumber: seat.seatNumber
        }))
      },
      { headers: this.auth.getAuthHeaders() }
    );
  }

  getBookings(): Observable<any[]> {
    return this.http.get<any[]>(`${this.api}/bookings`, {
      headers: this.auth.getAuthHeaders()
    });
  }
}
