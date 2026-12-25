import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { PedidoVentaService } from '../../../core/services/pedido-venta.service';
import { AuthService } from '../../../core/services/auth.service';
import { EstadoPedido, PedidoVenta } from '../../../core/models/pedido.models';
import { EstadoBadge } from '../../../shared/estado-badge/estado-badge';
import { mensajeError } from '../../../core/utils/api-error';

@Component({
  selector: 'app-pedido-venta-list',
  imports: [FormsModule, RouterLink, DatePipe, DecimalPipe, EstadoBadge],
  templateUrl: './pedido-venta-list.html',
  styleUrl: './pedido-venta-list.scss'
})
export class PedidoVentaList implements OnInit {
  private pedidoService = inject(PedidoVentaService);
  private auth = inject(AuthService);

  puedeCrear = this.auth.tieneRol('Admin', 'Comercial');

  estados: EstadoPedido[] = ['Borrador', 'Confirmado', 'Completado', 'Cancelado'];

  pedidos = signal<PedidoVenta[]>([]);
  cargando = signal(false);
  error = signal<string | null>(null);

  buscar = signal('');
  estado = signal<EstadoPedido | ''>('');

  pedidosFiltrados = computed(() => {
    const texto = this.buscar().trim().toLowerCase();
    return this.pedidos()
      .filter(p => !this.estado() || p.estado === this.estado())
      .filter(p => !texto
        || p.numero.toLowerCase().includes(texto)
        || p.codigoCliente.toLowerCase().includes(texto)
        || p.razonSocialCliente.toLowerCase().includes(texto));
  });

  ngOnInit(): void {
    this.cargando.set(true);
    this.pedidoService.getPedidos().subscribe({
      next: p => {
        this.pedidos.set(p);
        this.cargando.set(false);
      },
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeError(e, 'No se han podido cargar los pedidos.'));
        this.cargando.set(false);
      }
    });
  }
}
