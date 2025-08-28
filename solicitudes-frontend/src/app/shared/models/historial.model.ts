export interface HistorialResponse{
    codigoSolicitud: number,
    usuarioElimino: string,
    motivo: string,
    usuarioSolicitante: string,
    detalle: string,
    date_Add: Date
}

export interface ApiResponseHistorial {
    isSuccess: boolean;
    message: string;
    item: any;
    data: HistorialResponse[];
}