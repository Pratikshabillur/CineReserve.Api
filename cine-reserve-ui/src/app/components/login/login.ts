import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  username = '';
  password = '';

  constructor(
    private auth: AuthService,
    private router: Router
  ) {}

  login() {
    const data = {
      username: this.username,
      password: this.password
    };

    this.auth.login(data)
      .subscribe({
        next: (res: any) => {
          if (res?.token) {
            this.auth.saveToken(res.token);
          }

          if (res?.role === 'Admin') {
            this.router.navigate(['/admin']);
          } else {
            this.router.navigate(['/movies']);
          }
        },
        error: () => {
          alert('Invalid login');
        }
      });
  }
}
