import { Component, OnInit, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormArray, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { PedidoCompraService } from '../../../core/services/pedido-compra.service';
import { ProveedorService } from '../../../core/services/proveedor.service';
import { ProductoService } from '../../../core/services/producto.service';
import { MaestrosService } from '../../../core/services/maestros.service';
import { Proveedor } from '../../../core/models/proveedor.models';
import { Producto } from '../../../core/models/producto.models';
import { TipoIva } from '../../../core/models/maestros.models';
import { mensajeError } from '../../../core/utils/api-error';

@Component({
  selector: 'app-pedido-compra-form',
  imports: [ReactiveFormsModule, RouterLink, DecimalPipe],
  templateUrl: './pedido-compra-form.html',
  styleUrl: './pedido-compra-form.scss'
})
export class PedidoCompraForm implements OnInit {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private pedidoService = inject(PedidoCompraService);
  private proveedorService = inject(ProveedorService);
  private productoService = inject(ProductoService);
  private maestrosService = inject(MaestrosService);

  proveedors = signal<Proveedor[]>([]);
  productos = signal<Producto[]>([]);
  tiposIva = signal<TipoIva[]>([]);
  guardando = signal(false);
  error = signal<string | null>(null);

  form = this.fb.group({
    codigoProveedor: ['', Validators.required],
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
    // Solo proveedors y productos activos (la API no deja usar los dados de baja)
    this.proveedorService.getProveedors().subscribe(c => this.proveedors.set(c.filter(x => x.activo)));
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

  // Al elegir un producto, se propone su precio de compra (el usuario puede cambiarlo)
  alElegirProducto(indice: number): void {
    const linea = this.lineas.at(indice);
    const producto = this.buscarProducto(linea.value.codigoProducto);
    if (producto) {
      linea.patchValue({ precioUnitario: producto.precioCompra });
    }
  }

  // ── Estimación de importes (orientativa: los definitivos los calcula la API) ──

  baseLinea(indice: number): number {
    const l = this.valores().lineas?.[indice];
    if (!l) return 0;
    const precio = l.precioUnitario ?? this.buscarProducto(l.codigoProducto)?.precioCompra ?? 0;
    const bruto = (l.cantidad ?? 0) * precio;
    return bruto - bruto * (l.porcentajeDescuento ?? 0) / 100;
  }

  baseTotal(): number {
    return (this.valores().lineas ?? []).reduce((suma, _, i) => suma + this.baseLinea(i), 0);
  }

  ivaEstimado(): number {
    const regimen = this.buscarProveedor(this.valores().codigoProveedor)?.regimenIva;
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
      codigoProveedor: v.codigoProveedor!,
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
      next: pedido => this.router.navigate(['/pedidos-compra', pedido.numero]),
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

  private buscarProveedor(codigo: string | null | undefined): Proveedor | undefined {
    return this.proveedors().find(c => c.codigoProveedor === codigo);
  }

  private hoy(): string {
    return new Date().toISOString().substring(0, 10);   // "2026-12-25", el formato de <input type="date">
  }
}
