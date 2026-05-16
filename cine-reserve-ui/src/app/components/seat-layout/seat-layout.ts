import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CommonModule } from '@angular/common';
import { BookingService } from '../../services/booking';

@Component({
  selector: 'app-seat-layout',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './seat-layout.html',
  styleUrl: './seat-layout.css',
})
export class SeatLayout implements OnInit {
  showId = '';
  seats: any[] = [];
  selectedSeats = new Set<string>();
  showTitle = '';

  constructor(
    private route: ActivatedRoute,
    private bookingService: BookingService
  ) {}

  ngOnInit() {
    this.showId = this.route.snapshot.paramMap.get('id') || '';

    if (this.showId) {
      this.loadSeats();
    }
  }

  loadSeats() {
    this.bookingService.getSeats(this.showId).subscribe({
      next: (res) => {
        const seats = res?.seats || res || [];
        this.seats = seats.map((seat: any) => ({
          id: `${seat.row}-${seat.seatNumber}`,
          row: seat.row,
          seatNumber: seat.seatNumber,
          status: seat.status,
          available: seat.status?.toLowerCase() !== 'sold',
          label: `${seat.row}${seat.seatNumber}`
        }));
        this.showTitle = res?.show?.title || res?.showTitle || `Show ${this.showId}`;
      },
      error: (err) => {
        console.error(err);
        alert('Failed to load seat layout.');
      }
    });
  }

  toggleSeat(seat: any) {
    if (!seat?.available) {
      return;
    }
    if (this.selectedSeats.has(seat.id)) {
      this.selectedSeats.delete(seat.id);
    } else {
      this.selectedSeats.add(seat.id);
    }
  }

  bookSeats() {
    if (this.selectedSeats.size === 0) {
      alert('Select at least one seat to book.');
      return;
    }

    const seatsToBook = this.seats.filter((seat) => this.selectedSeats.has(seat.id));

    this.bookingService.bookSeats(this.showId, seatsToBook).subscribe({
      next: () => {
        alert('Seats booked successfully.');
        this.selectedSeats.clear();
        this.loadSeats();
      },
      error: (err) => {
        console.error(err);
        const apiError = err.error?.error || err.error || err.message;
        alert(apiError || 'Booking failed.');
      }
    });
  }
}
