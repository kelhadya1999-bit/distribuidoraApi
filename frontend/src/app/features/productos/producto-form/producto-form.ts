import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ProductoService } from '../../../core/services/producto.service';
import { CategoriaService } from '../../../core/services/categoria.service';
import { MaestrosService } from '../../../core/services/maestros.service';
import { AuthService } from '../../../core/services/auth.service';
import { Categoria } from '../../../core/models/categoria.models';
import { TipoIva, UnidadMedida } from '../../../core/models/maestros.models';
import { mensajeError } from '../../../core/utils/api-error';

@Component({
  selector: 'app-producto-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './producto-form.html',
  styleUrl: './producto-form.scss'
})
export class ProductoForm implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private productoService = inject(ProductoService);
  private categoriaService = inject(CategoriaService);
  private maestrosService = inject(MaestrosService);
  private auth = inject(AuthService);

  // Código del producto que se edita (null = alta)
  codigo: string | null = null;

  categorias = signal<Categoria[]>([]);
  unidades = signal<UnidadMedida[]>([]);
  tiposIva = signal<TipoIva[]>([]);
  guardando = signal(false);
  error = signal<string | null>(null);
  activo = signal(true);

  // Solo Admin y Almacen pueden modificar productos (lo mismo que exige la API)
  puedeEditar = this.auth.tieneRol('Admin', 'Almacen');

  form = this.fb.group({
    codigoProducto: ['', [Validators.required, Validators.maxLength(20)]],
    nombre: ['', [Validators.required, Validators.maxLength(150)]],
    descripcion: ['', Validators.maxLength(500)],
    precioVenta: [0, [Validators.required, Validators.min(0.01)]],
    precioCompra: [0, [Validators.required, Validators.min(0)]],
    stockMinimo: [0, [Validators.required, Validators.min(0)]],
    codigoCategoria: ['GEN'],
    codigoMedida: ['UD'],
    codigoIva: ['G']
  });

  get esEdicion(): boolean {
    return this.codigo !== null;
  }

  ngOnInit(): void {
    // Datos de los desplegables
    this.categoriaService.getCategorias().subscribe(c => this.categorias.set(c));
    this.maestrosService.getUnidadesMedida().subscribe(u => this.unidades.set(u));
    this.maestrosService.getTiposIva().subscribe(t => this.tiposIva.set(t));

    // Si la URL trae un código, es una edición: cargar el producto
    this.codigo = this.route.snapshot.paramMap.get('codigo');

    if (this.esEdicion) {
      this.form.controls.codigoProducto.disable();   // el código no se puede cambiar

      this.productoService.getProducto(this.codigo!).subscribe({
        next: p => {
          this.form.patchValue(p);
          this.activo.set(p.activo);
        },
        error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se ha podido cargar el producto.'))
      });
    }

    if (!this.puedeEditar) {
      this.form.disable();   // solo lectura para Comercial y Lector
    }
  }

  guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.guardando.set(true);
    this.error.set(null);

    const valores = this.form.getRawValue();
    const datos = {
      nombre: valores.nombre!,
      descripcion: valores.descripcion || null,
      precioVenta: Number(valores.precioVenta),
      precioCompra: Number(valores.precioCompra),
      stockMinimo: Number(valores.stockMinimo),
      codigoCategoria: valores.codigoCategoria,
      codigoMedida: valores.codigoMedida,
      codigoIva: valores.codigoIva
    };

    const peticion = this.esEdicion
      ? this.productoService.modificar(this.codigo!, datos)
      : this.productoService.crear({ ...datos, codigoProducto: valores.codigoProducto! });

    peticion.subscribe({
      next: () => this.router.navigate(['/productos']),
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeError(e, 'No se ha podido guardar el producto.'));
        this.guardando.set(false);
      }
    });
  }

  darDeBaja(): void {
    if (!confirm(`¿Dar de baja el producto ${this.codigo}? Dejará de aparecer en los listados de activos.`)) {
      return;
    }

    this.productoService.darDeBaja(this.codigo!).subscribe({
      next: () => this.router.navigate(['/productos']),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se ha podido dar de baja el producto.'))
    });
  }

  // ¿Mostrar el error de un campo? (solo si es inválido y el usuario ya lo ha tocado)
  invalido(campo: string): boolean {
    const control = this.form.get(campo);
    return !!control && control.invalid && control.touched;
  }
}
