import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Proveedor, ProveedorAlta, ProveedorModificacion } from '../models/proveedor.models';

@Injectable({ providedIn: 'root' })
export class ProveedorService {
  private http = inject(HttpClient);
  private url = `${environment.apiUrl}/proveedor`;

  getProveedores(): Observable<Proveedor[]> {
    return this.http.get<Proveedor[]>(this.url);
  }

  getProveedor(codigo: string): Observable<Proveedor> {
    return this.http.get<Proveedor>(`${this.url}/${encodeURIComponent(codigo)}`);
  }

  crear(proveedor: ProveedorAlta): Observable<Proveedor> {
    return this.http.post<Proveedor>(this.url, proveedor);
  }

  modificar(codigo: string, proveedor: ProveedorModificacion): Observable<Proveedor> {
    return this.http.put<Proveedor>(`${this.url}/${encodeURIComponent(codigo)}`, proveedor);
  }

  darDeBaja(codigo: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${encodeURIComponent(codigo)}`);
  }
}
