import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { AccionPedidoCompra, PedidoCompraService } from '../../../core/services/pedido-compra.service';
import { AuthService } from '../../../core/services/auth.service';
import { PedidoCompra } from '../../../core/models/pedido.models';
import { mensajeError } from '../../../core/utils/api-error';
import { EstadoBadge } from '../../../shared/estado-badge/estado-badge';

@Component({
  selector: 'app-pedido-compra-detalle',
  imports: [RouterLink, CurrencyPipe, DatePipe, DecimalPipe, EstadoBadge],
  templateUrl: './pedido-compra-detalle.html',
  styleUrl: './pedido-compra-detalle.scss'
})
export class PedidoCompraDetalle implements OnInit {
  private route = inject(ActivatedRoute);
  private pedidoService = inject(PedidoCompraService);
  private auth = inject(AuthService);

  private numero = '';
  private puedeGestionar = this.auth.tieneRol('Admin', 'Almacen');

  pedido = signal<PedidoCompra | null>(null);
  error = signal<string | null>(null);
  procesando = signal(false);

  // Qué botones se ven según el estado del pedido y el rol
  puedeConfirmar = computed(() => this.puedeGestionar && this.pedido()?.estado === 'Borrador');
  puedeRecibir = computed(() => this.puedeGestionar && this.pedido()?.estado === 'Confirmado');
  puedeCancelar = computed(() => {
    const estado = this.pedido()?.estado;
    return this.puedeGestionar && (estado === 'Borrador' || estado === 'Confirmado');
  });

  ngOnInit(): void {
    this.numero = this.route.snapshot.paramMap.get('numero') ?? '';
    this.cargar();
  }

  cargar(): void {
    this.pedidoService.getPedido(this.numero).subscribe({
      next: p => this.pedido.set(p),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se ha podido cargar el pedido.'))
    });
  }

  ejecutar(accion: AccionPedidoCompra, mensaje: string): void {
    if (!confirm(mensaje)) {
      return;
    }
    this.procesando.set(true);
    this.error.set(null);

    this.pedidoService.ejecutarAccion(this.numero, accion).subscribe({
      next: () => {
        this.procesando.set(false);
        this.cargar();
      },
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeError(e, 'No se ha podido completar la acción.'));
        this.procesando.set(false);
      }
    });
  }
}
