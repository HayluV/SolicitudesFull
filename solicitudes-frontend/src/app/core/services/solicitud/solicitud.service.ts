
import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, SolicitudRequest, SolicitudResponse } from '../../../shared/models/solicitud.model';

@Injectable({ providedIn: 'root' })
export class SolicitudService {
    private apiUrl = 'https://localhost:7280/Solicitud';
    constructor(private http: HttpClient) { }

    listarSolicitudes(): Observable<SolicitudResponse[]> {
        return this.http.get<ApiResponse>(`${this.apiUrl}/SpList`)
            .pipe(
                map(res => res.data)
            );
    }
    crearSolicitud(idUser: number, detalle: string): Observable<ApiResponse> {
        const body = {
            id: 0,
            idUser: idUser,
            detalle: detalle,
            dateAdd: new Date().toISOString(),
            dateUpdate: new Date().toISOString(),
            status: true
        };

        return this.http.post<ApiResponse>('https://localhost:7280/Solicitud/SpCreate', body);
    }

    eliminarSolicitud(idSolicitud: number, idUser: number, motivo: string): Observable<ApiResponse> {
        const params = {
            idSolicitud: idSolicitud.toString(),
            idUser: idUser.toString(),
            motivo: motivo
        };
        return this.http.delete<ApiResponse>('https://localhost:7280/Solicitud/SpDelete', { params });
    }
    actualizarSolicitud(idSolicitud: number, request: SolicitudRequest): Observable<ApiResponse> {
        const params = new HttpParams().set('idSolicitud', idSolicitud.toString());

        return this.http.put<ApiResponse>(
            `${this.apiUrl}/SpUpdate`,
            request,
            { params }
        );
    }
}