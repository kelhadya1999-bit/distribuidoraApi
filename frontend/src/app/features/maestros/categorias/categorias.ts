import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { CategoriaService } from '../../../core/services/categoria.service';
import { AuthService } from '../../../core/services/auth.service';
import { Categoria } from '../../../core/models/categoria.models';
import { mensajeError } from '../../../core/utils/api-error';

@Component({
  selector: 'app-categorias',
  imports: [ReactiveFormsModule],
  templateUrl: './categorias.html',
  styleUrl: './categorias.scss'
})
export class Categorias implements OnInit {
  private fb = inject(FormBuilder);
  private categoriaService = inject(CategoriaService);
  private auth = inject(AuthService);

  puedeEditar = this.auth.tieneRol('Admin', 'Almacen');

  categorias = signal<Categoria[]>([]);
  editando = signal<string | null>(null);   // código en edición (null = alta)
  error = signal<string | null>(null);
  guardando = signal(false);

  form = this.fb.nonNullable.group({
    codigoCategoria: ['', [Validators.required, Validators.maxLength(20)]],
    nombre: ['', [Validators.required, Validators.maxLength(100)]]
  });

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.categoriaService.getCategorias().subscribe({
      next: c => this.categorias.set(c),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se han podido cargar las categorías.'))
    });
  }

  editar(c: Categoria): void {
    this.editando.set(c.codigoCategoria);
    this.form.reset({ codigoCategoria: c.codigoCategoria, nombre: c.nombre });
    this.form.controls.codigoCategoria.disable();   // el código no se puede cambiar
    this.error.set(null);
  }

  nueva(): void {
    this.editando.set(null);
    this.form.reset({ codigoCategoria: '', nombre: '' });
    this.form.controls.codigoCategoria.enable();
    this.error.set(null);
  }

  guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.guardando.set(true);
    this.error.set(null);

    const v = this.form.getRawValue();
    const codigo = this.editando();
    const peticion = codigo
      ? this.categoriaService.modificar(codigo, v.nombre)
      : this.categoriaService.crear(v);

    peticion.subscribe({
      next: () => {
        this.guardando.set(false);
        this.nueva();
        this.cargar();
      },
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeError(e, 'No se ha podido guardar la categoría.'));
        this.guardando.set(false);
      }
    });
  }

  eliminar(c: Categoria): void {
    if (!confirm(`¿Eliminar la categoría ${c.codigoCategoria}?`)) {
      return;
    }
    this.categoriaService.eliminar(c.codigoCategoria).subscribe({
      next: () => this.cargar(),
      // 409 si tiene productos; 400 si es GEN
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se ha podido eliminar la categoría.'))
    });
  }

  invalido(campo: string): boolean {
    const control = this.form.get(campo);
    return !!control && control.invalid && control.touched;
  }
}
