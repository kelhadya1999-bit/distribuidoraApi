import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AccionPedidoVenta, PedidoVentaService } from '../../../core/services/pedido-venta.service';
import { AuthService } from '../../../core/services/auth.service';
import { PedidoVenta } from '../../../core/models/pedido.models';
import { EstadoBadge } from '../../../shared/estado-badge/estado-badge';
import { mensajeError } from '../../../core/utils/api-error';

@Component({
  selector: 'app-pedido-venta-detalle',
  imports: [RouterLink, DatePipe, DecimalPipe, EstadoBadge],
  templateUrl: './pedido-venta-detalle.html',
  styleUrl: './pedido-venta-detalle.scss'
})
export class PedidoVentaDetalle implements OnInit {
  private route = inject(ActivatedRoute);
  private pedidoService = inject(PedidoVentaService);
  private auth = inject(AuthService);

  pedido = signal<PedidoVenta | null>(null);
  error = signal<string | null>(null);
  mensaje = signal<string | null>(null);
  procesando = signal(false);

  // Qué botones se ven: según el ESTADO del pedido y el ROL del usuario
  // (las mismas reglas que aplica la API)
  puedeConfirmar = computed(() =>
    this.pedido()?.estado === 'Borrador' && this.auth.tieneRol('Admin', 'Comercial'));

  puedeServir = computed(() =>
    this.pedido()?.estado === 'Confirmado' && this.auth.tieneRol('Admin', 'Comercial', 'Almacen'));

  puedeCancelar = computed(() => {
    const estado = this.pedido()?.estado;
    return (estado === 'Borrador' || estado === 'Confirmado') && this.auth.tieneRol('Admin', 'Comercial');
  });

  ngOnInit(): void {
    const numero = this.route.snapshot.paramMap.get('numero')!;
    this.pedidoService.getPedido(numero).subscribe({
      next: p => this.pedido.set(p),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se ha podido cargar el pedido.'))
    });
  }

  ejecutar(accion: AccionPedidoVenta, textoConfirmacion: string): void {
    const pedido = this.pedido();
    if (!pedido || !confirm(textoConfirmacion)) {
      return;
    }

    this.procesando.set(true);
    this.error.set(null);
    this.mensaje.set(null);

    this.pedidoService.ejecutarAccion(pedido.numero, accion).subscribe({
      next: actualizado => {
        // La API devuelve el pedido con el estado nuevo: se sustituye y los botones se recalculan solos
        this.pedido.set(actualizado);
        this.mensaje.set(`Pedido ${actualizado.numero}: ${actualizado.estado}.`);
        this.procesando.set(false);
      },
      error: (e: HttpErrorResponse) => {
        // Aquí llegan, por ejemplo, el "Stock insuficiente…" (409) del servicio
        this.error.set(mensajeError(e, 'No se ha podido completar la acción.'));
        this.procesando.set(false);
      }
    });
  }
}
