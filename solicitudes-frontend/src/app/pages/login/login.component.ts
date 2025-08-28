import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../core/services/auth.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  loginForm: FormGroup;
  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.loginForm = this.fb.group({
      username: ['', Validators.required],
      password: ['', Validators.required]
    });
  }

  onSubmit() {
    if (this.loginForm.valid) {
      this.authService.login(this.loginForm.value).subscribe({
        next: (res) => {
          if (res.isSuccess && res.token) {
            
            Swal.fire({
              icon: 'success',
              title: '¡Credenciales correctas!',
              text: 'Serás redirigido a inicio',
              confirmButtonColor: '#3085d6',
              confirmButtonText: 'Ir a Inicio'
            }).then(() => {
              this.authService.saveToken(res.token);
              this.router.navigate(['/inicio']);
            });

          } else {
            this.errorMessage = res.message || 'Credenciales inválidas';
          }
        },
        error: (err) => {
          this.errorMessage = 'Error en el servidor: ' + err.message;
        }
      });
    }
  }
}
