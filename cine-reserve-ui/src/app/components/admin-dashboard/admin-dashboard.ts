import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MovieService, Movie } from '../../services/movie';
import { ShowService, Show } from '../../services/show';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css',
})
export class AdminDashboard implements OnInit {
  movies: Movie[] = [];
  shows: Show[] = [];

  constructor(
    private movieService: MovieService,
    private showService: ShowService
  ) {}

  ngOnInit() {
    this.movieService.getMovies().subscribe({
      next: (res) => {
        this.movies = res || [];
      },
      error: (err) => {
        console.error(err);
      }
    });

    this.showService.getShows().subscribe({
      next: (res) => {
        this.shows = res || [];
      },
      error: (err) => {
        console.error(err);
      }
    });
  }
}
