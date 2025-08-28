import { HistorialService } from './../../core/services/historial/historial.service';
import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { HistorialResponse } from '../../shared/models/historial.model';

@Component({
  selector: 'app-eliminadas',
  imports: [CommonModule],
  templateUrl: './eliminadas.component.html',
  styleUrl: './eliminadas.component.css'
})
export class EliminadasComponent {
  soli_eliminadas: HistorialResponse[] = [];
  errorMessage = '';
  
  constructor(private h: HistorialService) { }
    ngOnInit(): void {
      this.listarElim();
    }
  
    listarElim(): void {
      this.h.listarHistorial().subscribe({
        next: (res: HistorialResponse[]) => {
          this.soli_eliminadas = res;
        },
        error: (err) => {
          this.errorMessage = 'Error al cargar solicitudes: ' + err.message;
        }
      });
    }
}
