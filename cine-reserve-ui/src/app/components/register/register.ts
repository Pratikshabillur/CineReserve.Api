import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register {

  username = '';
  password = '';
  errorMessage = '';

  constructor(
    private auth: AuthService,
    private router: Router
  ) {}

  register() {
    this.errorMessage = '';

    if (!this.username.trim() || !this.password.trim()) {
      this.errorMessage = 'Username and password are required.';
      return;
    }

    this.auth.register({
      username: this.username,
      password: this.password
    }).subscribe({
      next: () => {
        alert('Registered successfully');
        this.router.navigate(['/']);
      },
      error: (err) => {
        const apiError = err.error?.error || err.error || err.message;
        if (typeof apiError === 'object') {
          this.errorMessage = JSON.stringify(apiError);
        } else {
          this.errorMessage = apiError || 'Registration failed';
        }
      }
    });
  }
}
