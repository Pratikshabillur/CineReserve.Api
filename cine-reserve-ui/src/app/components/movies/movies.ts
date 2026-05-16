import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MovieService, Movie } from '../../services/movie';

@Component({
  selector: 'app-movies',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './movies.html',
  styleUrl: './movies.css'
})
export class Movies implements OnInit {

  movies: Movie[] = [];

  constructor(
    private movieService: MovieService
  ) {}

  ngOnInit() {
    this.movieService
      .getMovies()
      .subscribe({
        next: (res) => {
          this.movies = res || [];
        },
        error: (err) => {
          console.error(err);
          alert('Failed to load movies.');
        }
      });
  }
}
