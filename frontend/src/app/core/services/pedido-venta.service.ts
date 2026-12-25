import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PedidoVenta } from '../models/pedido.models';
import { PedidoVentaAlta } from '../models/pedido.models';

export type AccionPedidoVenta = 'confirmar' | 'servir' | 'cancelar';

@Injectable({ providedIn: 'root' })
export class PedidoVentaService {
  private http = inject(HttpClient);
  private url = `${environment.apiUrl}/pedidoventa`;

  getPedidos(): Observable<PedidoVenta[]> {
    return this.http.get<PedidoVenta[]>(this.url);
  }

  getPedido(numero: string): Observable<PedidoVenta> {
    return this.http.get<PedidoVenta>(`${this.url}/${encodeURIComponent(numero)}`);
  }

  // Confirmar, servir o cancelar: POST sin cuerpo a /{numero}/{accion}
  ejecutarAccion(numero: string, accion: AccionPedidoVenta): Observable<PedidoVenta> {
    return this.http.post<PedidoVenta>(`${this.url}/${encodeURIComponent(numero)}/${accion}`, null);
  }

  crear(pedido: PedidoVentaAlta): Observable<PedidoVenta> {
    return this.http.post<PedidoVenta>(this.url, pedido);
  }
}
