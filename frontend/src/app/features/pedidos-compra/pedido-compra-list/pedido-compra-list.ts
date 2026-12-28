import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { PedidoCompraService } from '../../../core/services/pedido-compra.service';
import { AuthService } from '../../../core/services/auth.service';
import { PedidoCompra } from '../../../core/models/pedido.models';
import { mensajeError } from '../../../core/utils/api-error';
import { EstadoBadge } from '../../../shared/estado-badge/estado-badge';

@Component({
  selector: 'app-pedido-compra-list',
  imports: [RouterLink, CurrencyPipe, DatePipe, EstadoBadge],
  templateUrl: './pedido-compra-list.html',
  styleUrl: './pedido-compra-list.scss'
})
export class PedidoCompraList implements OnInit {
  private pedidoService = inject(PedidoCompraService);
  private auth = inject(AuthService);

  puedeCrear = this.auth.tieneRol('Admin', 'Almacen');

  pedidos = signal<PedidoCompra[]>([]);
  filtroEstado = signal('');
  cargando = signal(true);
  error = signal<string | null>(null);

  estados = ['Borrador', 'Confirmado', 'Completado', 'Cancelado'];

  pedidosFiltrados = computed(() => {
    const estado = this.filtroEstado();
    return estado ? this.pedidos().filter(p => p.estado === estado) : this.pedidos();
  });

  ngOnInit(): void {
    this.pedidoService.getPedidos().subscribe({
      next: p => {
        this.pedidos.set(p);
        this.cargando.set(false);
      },
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeError(e, 'No se han podido cargar los pedidos de compra.'));
        this.cargando.set(false);
      }
    });
  }

  cambiarFiltro(evento: Event): void {
    this.filtroEstado.set((evento.target as HTMLSelectElement).value);
  }
}
