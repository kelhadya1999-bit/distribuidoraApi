import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PagedResult, Producto, ProductoFiltros } from '../models/producto.models';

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
}
