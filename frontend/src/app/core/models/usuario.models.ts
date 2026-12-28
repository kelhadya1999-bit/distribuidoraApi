export interface Usuario {
  id: string;
  email: string;
  roles: string[];
  bloqueado: boolean;
}

export interface UsuarioAlta {
  email: string;
  password: string;
  roles: string[];
}
