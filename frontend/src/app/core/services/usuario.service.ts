import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Usuario, UsuarioAlta } from '../models/usuario.models';

@Injectable({ providedIn: 'root' })
export class UsuarioService {
  private http = inject(HttpClient);
  private url = `${environment.apiUrl}/usuario`;

  getUsuarios(): Observable<Usuario[]> {
    return this.http.get<Usuario[]>(this.url);
  }

  getRoles(): Observable<string[]> {
    return this.http.get<string[]>(`${this.url}/roles`);
  }

  crear(usuario: UsuarioAlta): Observable<Usuario> {
    return this.http.post<Usuario>(this.url, usuario);
  }

  cambiarRoles(id: string, roles: string[]): Observable<Usuario> {
    return this.http.put<Usuario>(`${this.url}/${id}/roles`, { roles });
  }

  bloquear(id: string): Observable<void> {
    return this.http.post<void>(`${this.url}/${id}/bloquear`, {});
  }

  desbloquear(id: string): Observable<void> {
    return this.http.post<void>(`${this.url}/${id}/desbloquear`, {});
  }
}
