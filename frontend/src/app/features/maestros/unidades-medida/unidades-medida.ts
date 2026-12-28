import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { MaestrosService } from '../../../core/services/maestros.service';
import { AuthService } from '../../../core/services/auth.service';
import { UnidadMedida } from '../../../core/models/maestros.models';
import { mensajeError } from '../../../core/utils/api-error';

@Component({
  selector: 'app-unidades-medida',
  imports: [ReactiveFormsModule],
  templateUrl: './unidades-medida.html',
  styleUrl: './unidades-medida.scss'
})
export class UnidadesMedida implements OnInit {
  private fb = inject(FormBuilder);
  private maestrosService = inject(MaestrosService);
  private auth = inject(AuthService);

  puedeEditar = this.auth.tieneRol('Admin', 'Almacen');

  unidades = signal<UnidadMedida[]>([]);
  editando = signal<string | null>(null);
  error = signal<string | null>(null);
  guardando = signal(false);

  form = this.fb.nonNullable.group({
    codigoMedida: ['', [Validators.required, Validators.maxLength(10)]],
    nombre: ['', [Validators.required, Validators.maxLength(50)]]
  });

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.maestrosService.getUnidadesMedida().subscribe({
      next: u => this.unidades.set(u),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se han podido cargar las unidades.'))
    });
  }

  editar(u: UnidadMedida): void {
    this.editando.set(u.codigoMedida);
    this.form.reset({ codigoMedida: u.codigoMedida, nombre: u.nombre });
    this.form.controls.codigoMedida.disable();
    this.error.set(null);
  }

  nueva(): void {
    this.editando.set(null);
    this.form.reset({ codigoMedida: '', nombre: '' });
    this.form.controls.codigoMedida.enable();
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
      ? this.maestrosService.modificarUnidad(codigo, v.nombre)
      : this.maestrosService.crearUnidad(v);

    peticion.subscribe({
      next: () => {
        this.guardando.set(false);
        this.nueva();
        this.cargar();
      },
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeError(e, 'No se ha podido guardar la unidad.'));
        this.guardando.set(false);
      }
    });
  }

  eliminar(u: UnidadMedida): void {
    if (!confirm(`¿Eliminar la unidad ${u.codigoMedida}?`)) {
      return;
    }
    this.maestrosService.eliminarUnidad(u.codigoMedida).subscribe({
      next: () => this.cargar(),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se ha podido eliminar la unidad.'))
    });
  }

  invalido(campo: string): boolean {
    const control = this.form.get(campo);
    return !!control && control.invalid && control.touched;
  }
}
