import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { HistorialResponse } from '../../../shared/models/historial.model';
import { ApiResponseHistorial } from '../../../shared/models/historial.model';
import { map, Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class HistorialService {
  private apiUrl = 'https://localhost:7280/Historial/SpList';
  constructor(private http: HttpClient) { }

  listarHistorial(): Observable<HistorialResponse[]> {
    return this.http.get<ApiResponseHistorial>(this.apiUrl)
      .pipe(
        map(res => res.data)
      );
  }
}
