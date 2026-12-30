import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PedidoCompra, PedidoCompraAlta } from '../models/pedido.models';

export type AccionPedidoCompra = 'confirmar' | 'recibir' | 'cancelar';

@Injectable({ providedIn: 'root' })
export class PedidoCompraService {
  private http = inject(HttpClient);
  private url = `${environment.apiUrl}/pedidocompra`;

  getPedidos(): Observable<PedidoCompra[]> {
    return this.http.get<PedidoCompra[]>(this.url);
  }

  getPedido(numero: string): Observable<PedidoCompra> {
    return this.http.get<PedidoCompra>(`${this.url}/${encodeURIComponent(numero)}`);
  }

  // Confirmar, recibir o cancelar: POST sin cuerpo a /{numero}/{accion}
  ejecutarAccion(numero: string, accion: AccionPedidoCompra): Observable<PedidoCompra> {
    return this.http.post<PedidoCompra>(`${this.url}/${encodeURIComponent(numero)}/${accion}`, null);
  }

  crear(pedido: PedidoCompraAlta): Observable<PedidoCompra> {
    return this.http.post<PedidoCompra>(this.url, pedido);
  }
}
