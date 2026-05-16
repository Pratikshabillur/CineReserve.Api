import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ShowService, Show } from '../../services/show';

@Component({
  selector: 'app-shows',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './shows.html',
  styleUrl: './shows.css',
})
export class Shows implements OnInit {
  shows: Show[] = [];

  constructor(private showService: ShowService) {}

  ngOnInit() {
    this.showService.getShows().subscribe({
      next: (res) => {
        this.shows = res || [];
      },
      error: (err) => {
        console.error(err);
        alert('Failed to load shows.');
      }
    });
  }
}
