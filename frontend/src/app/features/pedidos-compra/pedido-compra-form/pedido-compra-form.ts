import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { CurrencyPipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { toSignal } from '@angular/core/rxjs-interop';
import { PedidoCompraService } from '../../../core/services/pedido-compra.service';
import { ProveedorService } from '../../../core/services/proveedor.service';
import { ProductoService } from '../../../core/services/producto.service';
import { Proveedor } from '../../../core/models/proveedor.models';
import { Producto } from '../../../core/models/producto.models';
import { PedidoCompraAlta } from '../../../core/models/pedido.models';
import { mensajeError } from '../../../core/utils/api-error';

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

  proveedores = signal<Proveedor[]>([]);
  proveedoresActivos = computed(() => this.proveedores().filter(p => p.activo));

  // Productos ya buscados por código. null = no existe
  productos = signal<Record<string, Producto | null>>({});

  error = signal<string | null>(null);
  guardando = signal(false);

  form = this.fb.nonNullable.group({
    codigoProveedor: ['', Validators.required],
    fecha: [new Date().toISOString().substring(0, 10)],
    observaciones: [''],
    lineas: this.fb.array([this.nuevaLinea()])
  });

  // Estimación en pantalla; el cálculo definitivo (IVA, recargo, redondeos) lo hace la API
  private valores = toSignal(this.form.valueChanges, { initialValue: this.form.getRawValue() });

  baseEstimada = computed(() => {
    const lineas = this.valores().lineas ?? [];
    const productos = this.productos();
    let total = 0;
    for (const l of lineas) {
      const codigo = (l.codigoProducto ?? '').trim();
      const precio = l.precioUnitario ?? productos[codigo]?.precioCompra ?? 0;
      const cantidad = Number(l.cantidad ?? 0);
      const descuento = Number(l.porcentajeDescuento ?? 0);
      total += cantidad * Number(precio) * (1 - descuento / 100);
    }
    return Math.round(total * 100) / 100;
  });

  get lineas() {
    return this.form.controls.lineas;
  }

  ngOnInit(): void {
    this.proveedorService.getProveedores().subscribe({
      next: p => this.proveedores.set(p),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se han podido cargar los proveedores.'))
    });
  }

  nuevaLinea() {
    return this.fb.nonNullable.group({
      codigoProducto: ['', Validators.required],
      cantidad: [1, [Validators.required, Validators.min(0.001)]],
      precioUnitario: [null as number | null, Validators.min(0)],   // vacío = precio de compra del producto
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

  codigoDeLinea(indice: number): string {
    return this.lineas.at(indice).controls.codigoProducto.value.trim();
  }

  // Se llama al salir del campo de código
  buscarProducto(indice: number): void {
    const codigo = this.codigoDeLinea(indice);
    if (!codigo || codigo in this.productos()) {
      return;
    }
    this.productoService.getProducto(codigo).subscribe({
      next: p => this.productos.update(m => ({ ...m, [codigo]: p })),
      error: () => this.productos.update(m => ({ ...m, [codigo]: null }))
    });
  }

  productoDeLinea(indice: number): Producto | null | undefined {
    return this.productos()[this.codigoDeLinea(indice)];
  }

  guardar(): void {
    this.error.set(null);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();

    const lineaSinProducto = v.lineas.find(l => this.productos()[l.codigoProducto.trim()] === null);
    if (lineaSinProducto) {
      this.error.set(`El producto ${lineaSinProducto.codigoProducto} no existe.`);
      return;
    }

    const pedido: PedidoCompraAlta = {
      codigoProveedor: v.codigoProveedor,
      fecha: v.fecha || null,
      observaciones: v.observaciones || null,
      lineas: v.lineas.map(l => ({
        codigoProducto: l.codigoProducto.trim(),
        cantidad: Number(l.cantidad),
        porcentajeDescuento: Number(l.porcentajeDescuento) || 0,
        // null = la API usa el precio de compra del producto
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
