import { AuthService } from './../../core/services/auth.service';
import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormGroup, ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-registro',
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './registro.component.html',
  styleUrl: './registro.component.css'
})
export class RegistroComponent {
  registerForm: FormGroup;
  errorMessage = '';
  successMessage = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.registerForm = this.fb.group({
      username: ['', Validators.required],
      password: ['', Validators.required]
    });
  }
  onSubmit() {
    if (this.registerForm.valid) {
      this.authService.crearUser(this.registerForm.value).subscribe({
        next: (res) => {
          Swal.fire({
            icon: 'success',
            title: '¡Cuenta creada!',
            text: 'Ahora puedes iniciar sesión.',
            confirmButtonColor: '#3085d6',
            confirmButtonText: 'Ir a login'
          }).then(() => {
            this.router.navigate(['/login']);
          });
        },
        error: (err) => {
          this.errorMessage = 'Error en el servidor: ' + err.message;
        }
      });
    }
  }
}
