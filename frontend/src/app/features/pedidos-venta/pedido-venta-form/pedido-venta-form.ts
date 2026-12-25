import { Component, OnInit, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormArray, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { PedidoVentaService } from '../../../core/services/pedido-venta.service';
import { ClienteService } from '../../../core/services/cliente.service';
import { ProductoService } from '../../../core/services/producto.service';
import { MaestrosService } from '../../../core/services/maestros.service';
import { Cliente } from '../../../core/models/cliente.models';
import { Producto } from '../../../core/models/producto.models';
import { TipoIva } from '../../../core/models/maestros.models';
import { mensajeError } from '../../../core/utils/api-error';

@Component({
  selector: 'app-pedido-venta-form',
  imports: [ReactiveFormsModule, RouterLink, DecimalPipe],
  templateUrl: './pedido-venta-form.html',
  styleUrl: './pedido-venta-form.scss'
})
export class PedidoVentaForm implements OnInit {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private pedidoService = inject(PedidoVentaService);
  private clienteService = inject(ClienteService);
  private productoService = inject(ProductoService);
  private maestrosService = inject(MaestrosService);

  clientes = signal<Cliente[]>([]);
  productos = signal<Producto[]>([]);
  tiposIva = signal<TipoIva[]>([]);
  guardando = signal(false);
  error = signal<string | null>(null);

  form = this.fb.group({
    codigoCliente: ['', Validators.required],
    fecha: [this.hoy()],
    observaciones: ['', Validators.maxLength(500)],
    lineas: this.fb.array([this.nuevaLinea()])
  });

  // Signal con los valores del formulario: los totales se recalculan al escribir
  private valores = toSignal(this.form.valueChanges, { initialValue: this.form.value });

  get lineas(): FormArray {
    return this.form.controls.lineas;
  }

  ngOnInit(): void {
    // Solo clientes y productos activos (la API no deja usar los dados de baja)
    this.clienteService.getClientes().subscribe(c => this.clientes.set(c.filter(x => x.activo)));
    this.productoService
      .getProductos({ soloActivos: true, ordenarPor: 'nombre', ascendente: true, pagina: 1, tamanoPagina: 100 })
      .subscribe(r => this.productos.set(r.items));
    this.maestrosService.getTiposIva().subscribe(t => this.tiposIva.set(t));
  }

  // ── Líneas ──

  nuevaLinea() {
    return this.fb.group({
      codigoProducto: ['', Validators.required],
      cantidad: [1, [Validators.required, Validators.min(0.001)]],
      precioUnitario: [null as number | null, Validators.min(0)],
      porcentajeDescuento: [0, [Validators.min(0), Validators.max(100)]]
    });
  }

  anadirLinea(): void {
    this.lineas.push(this.nuevaLinea());
  }

  quitarLinea(indice: number): void {
    if (this.lineas.length > 1) {
      this.lineas.removeAt(indice);
    }
  }

  // Al elegir un producto, se propone su precio de venta (el usuario puede cambiarlo)
  alElegirProducto(indice: number): void {
    const linea = this.lineas.at(indice);
    const producto = this.buscarProducto(linea.value.codigoProducto);
    if (producto) {
      linea.patchValue({ precioUnitario: producto.precioVenta });
    }
  }

  // ── Estimación de importes (orientativa: los definitivos los calcula la API) ──

  baseLinea(indice: number): number {
    const l = this.valores().lineas?.[indice];
    if (!l) return 0;
    const precio = l.precioUnitario ?? this.buscarProducto(l.codigoProducto)?.precioVenta ?? 0;
    const bruto = (l.cantidad ?? 0) * precio;
    return bruto - bruto * (l.porcentajeDescuento ?? 0) / 100;
  }

  baseTotal(): number {
    return (this.valores().lineas ?? []).reduce((suma, _, i) => suma + this.baseLinea(i), 0);
  }

  ivaEstimado(): number {
    const regimen = this.buscarCliente(this.valores().codigoCliente)?.regimenIva;
    if (regimen && regimen !== 'General' && regimen !== 'RecargoEquivalencia') {
      return 0;   // intracomunitario, exportación, exento, no sujeto
    }
    return (this.valores().lineas ?? []).reduce((suma, l, i) => {
      const tipo = this.tiposIva().find(t => t.codigoIva === this.buscarProducto(l.codigoProducto)?.codigoIva);
      const porcentaje = (tipo?.porcentajeIva ?? 0)
        + (regimen === 'RecargoEquivalencia' ? (tipo?.porcentajeRecargo ?? 0) : 0);
      return suma + this.baseLinea(i) * porcentaje / 100;
    }, 0);
  }

  // ── Guardar ──

  guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.guardando.set(true);
    this.error.set(null);

    const v = this.form.getRawValue();
    this.pedidoService.crear({
      codigoCliente: v.codigoCliente!,
      fecha: v.fecha || null,
      observaciones: v.observaciones || null,
      lineas: v.lineas.map(l => ({
        codigoProducto: l.codigoProducto!,
        cantidad: Number(l.cantidad),
        precioUnitario: l.precioUnitario === null || l.precioUnitario === undefined ? null : Number(l.precioUnitario),
        porcentajeDescuento: Number(l.porcentajeDescuento ?? 0)
      }))
    }).subscribe({
      // Al crearlo, se abre su detalle (en Borrador, listo para confirmar)
      next: pedido => this.router.navigate(['/pedidos-venta', pedido.numero]),
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeError(e, 'No se ha podido crear el pedido.'));
        this.guardando.set(false);
      }
    });
  }

  // ── Auxiliares ──

  invalidoLinea(indice: number, campo: string): boolean {
    const control = this.lineas.at(indice).get(campo);
    return !!control && control.invalid && control.touched;
  }

  private buscarProducto(codigo: string | null | undefined): Producto | undefined {
    return this.productos().find(p => p.codigoProducto === codigo);
  }

  private buscarCliente(codigo: string | null | undefined): Cliente | undefined {
    return this.clientes().find(c => c.codigoCliente === codigo);
  }

  private hoy(): string {
    return new Date().toISOString().substring(0, 10);   // "2026-12-25", el formato de <input type="date">
  }
}
