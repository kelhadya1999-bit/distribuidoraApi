import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { CurrencyPipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { toSignal } from '@angular/core/rxjs-interop';
import { PedidoCompraService } from '../../../core/services/pedido-compra.service';
import { ProveedorService } from '../../../core/services/proveedor.service';
import { ProductoService } from '../../../core/services/producto.service';
import { MaestrosService } from '../../../core/services/maestros.service';
import { Proveedor } from '../../../core/models/proveedor.models';
import { Producto } from '../../../core/models/producto.models';
import { TipoIva } from '../../../core/models/maestros.models';
import { PedidoCompraAlta } from '../../../core/models/pedido.models';
import { mensajeError } from '../../../core/utils/api-error';

function redondear(valor: number): number {
  return Math.round(valor * 100) / 100;
}

@Component({
  selector: 'app-pedido-compra-form',
  imports: [ReactiveFormsModule, RouterLink, CurrencyPipe],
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

  proveedores = signal<Proveedor[]>([]);
  proveedoresActivos = computed(() => this.proveedores().filter(p => p.activo));
  productos = signal<Producto[]>([]);
  tiposIva = signal<TipoIva[]>([]);

  error = signal<string | null>(null);
  guardando = signal(false);

  form = this.fb.nonNullable.group({
    codigoProveedor: ['', Validators.required],
    fecha: [new Date().toISOString().substring(0, 10)],
    observaciones: [''],
    lineas: this.fb.array([this.nuevaLinea()])
  });

  // ── Estimación en pantalla (el cálculo definitivo lo hace la API) ──
  private valores = toSignal(this.form.valueChanges, { initialValue: this.form.getRawValue() });

  private proveedorSeleccionado = computed(() =>
    this.proveedores().find(p => p.codigoProveedor === this.valores().codigoProveedor)
  );

  basesLinea = computed(() =>
    (this.valores().lineas ?? []).map(l => {
      const producto = this.buscarProducto(l.codigoProducto);
      const precio = l.precioUnitario ?? producto?.precioCompra ?? 0;
      const cantidad = Number(l.cantidad ?? 0);
      const descuento = Number(l.porcentajeDescuento ?? 0);
      return redondear(cantidad * Number(precio) * (1 - descuento / 100));
    })
  );

  baseImponible = computed(() => redondear(this.basesLinea().reduce((suma, b) => suma + b, 0)));

  ivaEstimado = computed(() => {
    const regimen = this.proveedorSeleccionado()?.regimenIva ?? 'General';
    // Intracomunitario, exportación, exento y no sujeto: sin IVA
    if (regimen !== 'General' && regimen !== 'RecargoEquivalencia') {
      return 0;
    }
    const lineas = this.valores().lineas ?? [];
    const bases = this.basesLinea();
    let cuota = 0;
    lineas.forEach((l, i) => {
      const producto = this.buscarProducto(l.codigoProducto);
      const tipo = this.tiposIva().find(t => t.codigoIva === producto?.codigoIva);
      if (!tipo) {
        return;
      }
      const porcentaje = tipo.porcentajeIva + (regimen === 'RecargoEquivalencia' ? tipo.porcentajeRecargo : 0);
      cuota += bases[i] * porcentaje / 100;
    });
    return redondear(cuota);
  });

  total = computed(() => redondear(this.baseImponible() + this.ivaEstimado()));

  get lineas() {
    return this.form.controls.lineas;
  }

  ngOnInit(): void {
    this.proveedorService.getProveedores().subscribe({
      next: p => this.proveedores.set(p),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se han podido cargar los proveedores.'))
    });

    this.maestrosService.getTiposIva().subscribe({
      next: t => this.tiposIva.set(t)
    });

    this.cargarProductos();
  }

  private cargarProductos(): void {
    // Usa aquí los MISMOS parámetros que en tu pedido-venta-form.ts
    this.productoService.getProductos({ pagina: 1, tamanoPagina: 100 }).subscribe({
      next: r => this.productos.set(r.items.filter(p => p.activo)),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se han podido cargar los productos.'))
    });
  }

  private buscarProducto(codigo: string | undefined): Producto | undefined {
    return this.productos().find(p => p.codigoProducto === codigo);
  }

  nuevaLinea() {
    return this.fb.nonNullable.group({
      codigoProducto: ['', Validators.required],
      cantidad: [1, [Validators.required, Validators.min(0.001)]],
      precioUnitario: [null as number | null, Validators.min(0)],   // vacío = precio de compra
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

  precioPropuesto(indice: number): number | string {
    const codigo = this.lineas.at(indice).controls.codigoProducto.value;
    return this.buscarProducto(codigo)?.precioCompra ?? '';
  }

  guardar(): void {
    this.error.set(null);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();
    const pedido: PedidoCompraAlta = {
      codigoProveedor: v.codigoProveedor,
      fecha: v.fecha || null,
      observaciones: v.observaciones || null,
      lineas: v.lineas.map(l => ({
        codigoProducto: l.codigoProducto,
        cantidad: Number(l.cantidad),
        porcentajeDescuento: Number(l.porcentajeDescuento) || 0,
        precioUnitario: l.precioUnitario != null ? Number(l.precioUnitario) : null
      }))
    };

    this.guardando.set(true);
    this.pedidoService.crear(pedido).subscribe({
      next: creado => this.router.navigate(['/pedidos-compra', creado.numero]),
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeError(e, 'No se ha podido crear el pedido.'));
        this.guardando.set(false);
      }
    });
  }

  invalido(campo: string): boolean {
    const control = this.form.get(campo);
    return !!control && control.invalid && control.touched;
  }

  invalidoLinea(indice: number, campo: string): boolean {
    const control = this.lineas.at(indice).get(campo);
    return !!control && control.invalid && control.touched;
  }
}
