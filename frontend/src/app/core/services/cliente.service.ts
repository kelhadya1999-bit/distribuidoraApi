import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Cliente, ClienteAlta, ClienteModificacion } from '../models/cliente.models';

@Injectable({ providedIn: 'root' })
export class ClienteService {
  private http = inject(HttpClient);
  private url = `${environment.apiUrl}/cliente`;

  getClientes(): Observable<Cliente[]> {
    return this.http.get<Cliente[]>(this.url);
  }

  getCliente(codigo: string): Observable<Cliente> {
    return this.http.get<Cliente>(`${this.url}/${encodeURIComponent(codigo)}`);
  }

  crear(cliente: ClienteAlta): Observable<Cliente> {
    return this.http.post<Cliente>(this.url, cliente);
  }

  modificar(codigo: string, cliente: ClienteModificacion): Observable<Cliente> {
    return this.http.put<Cliente>(`${this.url}/${encodeURIComponent(codigo)}`, cliente);
  }

  darDeBaja(codigo: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${encodeURIComponent(codigo)}`);
  }
}
