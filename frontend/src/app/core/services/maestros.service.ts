import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { TipoIva, UnidadMedida } from '../models/maestros.models';

@Injectable({ providedIn: 'root' })
export class MaestrosService {
  private http = inject(HttpClient);

  getUnidadesMedida(): Observable<UnidadMedida[]> {
    return this.http.get<UnidadMedida[]>(`${environment.apiUrl}/unidadmedida`);
  }

  getTiposIva(): Observable<TipoIva[]> {
    return this.http.get<TipoIva[]>(`${environment.apiUrl}/tipoiva`);
  }
}
