import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BookingService } from '../../services/booking';

@Component({
  selector: 'app-bookings',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './bookings.html',
  styleUrls: ['./bookings.css']
})
export class Bookings implements OnInit {
  bookings: any[] = [];
  loading = false;
  error = '';

  constructor(private bookingService: BookingService) {}

  ngOnInit() {
    this.loadBookings();
  }

  loadBookings() {
    this.loading = true;
    this.error = '';

    this.bookingService.getBookings().subscribe({
      next: (res) => {
        this.bookings = res || [];
        this.loading = false;
      },
      error: (err) => {
        console.error(err);
        this.error = err.error?.error || err.error || 'Failed to load bookings.';
        this.loading = false;
      }
    });
  }
}
