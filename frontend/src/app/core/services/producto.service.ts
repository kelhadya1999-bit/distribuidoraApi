import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PagedResult, Producto, ProductoAlta, ProductoFiltros, ProductoModificacion } from '../models/producto.models';

@Injectable({ providedIn: 'root' })
export class ProductoService {
  private http = inject(HttpClient);
  private url = `${environment.apiUrl}/producto`;

  getProductos(filtros: ProductoFiltros): Observable<PagedResult<Producto>> {
    // Solo se envían los filtros que tienen valor
    let params = new HttpParams();
    for (const [clave, valor] of Object.entries(filtros)) {
      if (valor !== undefined && valor !== null && valor !== '') {
        params = params.set(clave, String(valor));
      }
    }
    return this.http.get<PagedResult<Producto>>(this.url, { params });
  }
  getProducto(codigo: string): Observable<Producto> {
    return this.http.get<Producto>(`${this.url}/codigo/${encodeURIComponent(codigo)}`);
  }

  crear(producto: ProductoAlta): Observable<Producto> {
    return this.http.post<Producto>(this.url, producto);
  }

  modificar(codigo: string, producto: ProductoModificacion): Observable<Producto> {
    return this.http.put<Producto>(`${this.url}/${encodeURIComponent(codigo)}`, producto);
  }

  darDeBaja(codigo: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${encodeURIComponent(codigo)}`);
  }
}
