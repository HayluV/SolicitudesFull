export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  isSuccess: boolean;
  message: string;
  item: {
    username: string;
    password: string | null;
    idUser: number;
    mensaje: string;
    flag: number;
  };
  token: string;
}
