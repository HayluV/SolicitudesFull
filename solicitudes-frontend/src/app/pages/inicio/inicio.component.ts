import { initFlowbite } from 'flowbite';
import { Component } from '@angular/core';
import { SolicitudRequest, SolicitudResponse } from '../../shared/models/solicitud.model';
import { SolicitudService } from '../../core/services/solicitud/solicitud.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../core/services/auth.service';

type ModalMode = 'crear' | 'editar' | 'eliminar';

@Component({
  selector: 'app-inicio',
  imports: [CommonModule, FormsModule],
  templateUrl: './inicio.component.html',
  styleUrls: ['./inicio.component.css']
})
export class InicioComponent {
  solicitudes: SolicitudResponse[] = [];

  mostrarModal = false;
  modalModo: ModalMode = 'crear';

  // Variables para crear/editar
  nuevoDetalle: string = '';
  solicitudEditando!: SolicitudResponse | null;

  // Variables para eliminar
  solicitudSeleccionada!: SolicitudResponse | null;
  motivoEliminacion: string = '';

  errorMessage = '';

  constructor(private s: SolicitudService, private authService: AuthService) { }

  ngOnInit(): void {
    this.listarSolicitudes();
    initFlowbite();
  }

  listarSolicitudes(): void {
    this.s.listarSolicitudes().subscribe({
      next: (res: SolicitudResponse[]) => {
        this.solicitudes = res;
      },
      error: (err) => {
        this.errorMessage = 'Error al cargar solicitudes: ' + err.message;
      }
    });
  }

  // Abrir modal x acción
  abrirModalCrear(): void {
    this.modalModo = 'crear';
    this.nuevoDetalle = '';
    this.mostrarModal = true;
  }

  editarSolicitud(solicitud: SolicitudResponse): void {
    this.modalModo = 'editar';
    this.solicitudEditando = { ...solicitud };
    this.mostrarModal = true;
  }

  eliminarSolicitud(solicitud: SolicitudResponse): void {
    this.modalModo = 'eliminar';
    this.solicitudSeleccionada = solicitud;
    this.motivoEliminacion = '';
    this.mostrarModal = true;
  }

  cancelarModal(): void {
    this.mostrarModal = false;
    this.solicitudEditando = null;
    this.solicitudSeleccionada = null;
    this.nuevoDetalle = '';
    this.motivoEliminacion = '';
  }

  confirmarModal(): void {
    switch (this.modalModo) {
      case 'crear':
        this.confirmarCreacion();
        break;
      case 'editar':
        this.confirmarEdicion();
        break;
      case 'eliminar':
        this.confirmarEliminacion();
        break;
    }
  }

  private confirmarCreacion(): void {
    if (!this.nuevoDetalle.trim()) {
      alert('El detalle no puede estar vacío.');
      return;
    }

    const idUser = this.authService.getUserIdFromStorage();
    if (!idUser) {
      alert('Usuario no autenticado.');
      return;
    }

    this.s.crearSolicitud(idUser, this.nuevoDetalle).subscribe({
      next: (res) => {
        if (res.isSuccess) {
          alert('Solicitud creada correctamente.');
          this.listarSolicitudes();
        } else {
          alert('Error al crear: ' + res.message);
        }
        this.cancelarModal();
      },
      error: (err) => {
        this.errorMessage = 'Error al crear solicitud: ' + err.message;
        this.cancelarModal();
      }
    });
  }

  private confirmarEdicion(): void {
    if (!this.solicitudEditando || !this.solicitudEditando.detalle.trim()) {
      alert('El detalle no puede estar vacío.');
      return;
    }

    const idUser = this.authService.getUserIdFromStorage();
    if (!idUser) {
      alert('Usuario no autenticado.');
      return;
    }
    const request: SolicitudRequest = {
      idUser,
      detalle: this.solicitudEditando.detalle
    };

    this.s.actualizarSolicitud(this.solicitudEditando.id, request).subscribe({
      next: (res) => {
        if (res.isSuccess) {
          alert('Solicitud actualizada correctamente.');
          this.listarSolicitudes();
        } else {
          alert('Error al actualizar: ' + res.message);
        }
        this.cancelarModal();
      },
      error: (err) => {
        this.errorMessage = 'Error al actualizar solicitud: ' + err.message;
        this.cancelarModal();
      }
    });
  }

  private confirmarEliminacion(): void {
    if (!this.motivoEliminacion.trim()) {
      alert('Debes ingresar un motivo para eliminar la solicitud.');
      return;
    }

    if (!this.solicitudSeleccionada) {
      alert('No se seleccionó ninguna solicitud para eliminar.');
      return;
    }

    const idUser = this.authService.getUserIdFromStorage();
    if (!idUser) {
      alert('Usuario no autenticado.');
      return;
    }
    const idSolicitud = this.solicitudSeleccionada.id;

    this.s.eliminarSolicitud(idSolicitud, idUser, this.motivoEliminacion).subscribe({
      next: (res) => {
        if (res.isSuccess) {
          alert('Solicitud eliminada correctamente.');
          this.listarSolicitudes();
        } else {
          alert('Error al eliminar: ' + res.message);
        }
        this.cancelarModal();
      },
      error: (err) => {
        this.errorMessage = 'Error al eliminar solicitud: ' + err.message;
        this.cancelarModal();
      }
    });
  }
}
