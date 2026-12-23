//interficies que reflejan los modelos DTO
export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  expira: string;      // fecha en formato ISO
  email: string;
  roles: string[];
}
