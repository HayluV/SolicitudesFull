export interface SolicitudResponse {
    id : number,
    username : string,
    detalle : string,
    modifico: boolean,
    date_add: Date
}
export interface SolicitudRequest {
  idUser: number;
  detalle: string;
}

export interface ApiResponse {
    isSuccess: boolean;
    message: string;
    item: any;
    data: SolicitudResponse[];
}