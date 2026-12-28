import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { TipoIva, TipoIvaAlta, TipoIvaModificacion, UnidadMedida, UnidadMedidaAlta } from '../models/maestros.models';

@Injectable({ providedIn: 'root' })
export class MaestrosService {
  private http = inject(HttpClient);
  private urlUnidades = `${environment.apiUrl}/unidadmedida`;
  private urlIva = `${environment.apiUrl}/tipoiva`;

  // ── Unidades de medida ──
  getUnidadesMedida(): Observable<UnidadMedida[]> {
    return this.http.get<UnidadMedida[]>(this.urlUnidades);
  }

  crearUnidad(unidad: UnidadMedidaAlta): Observable<UnidadMedida> {
    return this.http.post<UnidadMedida>(this.urlUnidades, unidad);
  }

  modificarUnidad(codigo: string, nombre: string): Observable<UnidadMedida> {
    return this.http.put<UnidadMedida>(`${this.urlUnidades}/${encodeURIComponent(codigo)}`, { nombre });
  }

  eliminarUnidad(codigo: string): Observable<void> {
    return this.http.delete<void>(`${this.urlUnidades}/${encodeURIComponent(codigo)}`);
  }

  // ── Tipos de IVA ──
  getTiposIva(): Observable<TipoIva[]> {
    return this.http.get<TipoIva[]>(this.urlIva);
  }

  crearTipoIva(tipo: TipoIvaAlta): Observable<TipoIva> {
    return this.http.post<TipoIva>(this.urlIva, tipo);
  }

  modificarTipoIva(codigo: string, tipo: TipoIvaModificacion): Observable<TipoIva> {
    return this.http.put<TipoIva>(`${this.urlIva}/${encodeURIComponent(codigo)}`, tipo);
  }

  eliminarTipoIva(codigo: string): Observable<void> {
    return this.http.delete<void>(`${this.urlIva}/${encodeURIComponent(codigo)}`);
  }
}
