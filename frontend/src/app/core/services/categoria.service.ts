import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Categoria, CategoriaAlta } from '../models/categoria.models';

@Injectable({ providedIn: 'root' })
export class CategoriaService {
  private http = inject(HttpClient);
  private url = `${environment.apiUrl}/categoria`;

  getCategorias(): Observable<Categoria[]> {
    return this.http.get<Categoria[]>(this.url);
  }

  crear(categoria: CategoriaAlta): Observable<Categoria> {
    return this.http.post<Categoria>(this.url, categoria);
  }

  modificar(codigo: string, nombre: string): Observable<Categoria> {
    return this.http.put<Categoria>(`${this.url}/${encodeURIComponent(codigo)}`, { nombre });
  }

  eliminar(codigo: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${encodeURIComponent(codigo)}`);
  }
}
