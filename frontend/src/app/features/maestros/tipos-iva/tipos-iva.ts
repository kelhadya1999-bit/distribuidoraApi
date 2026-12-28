import { Component, OnInit, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { MaestrosService } from '../../../core/services/maestros.service';
import { AuthService } from '../../../core/services/auth.service';
import { TipoIva } from '../../../core/models/maestros.models';
import { mensajeError } from '../../../core/utils/api-error';

@Component({
  selector: 'app-tipos-iva',
  imports: [ReactiveFormsModule, DecimalPipe],
  templateUrl: './tipos-iva.html',
  styleUrl: './tipos-iva.scss'
})
export class TiposIva implements OnInit {
  private fb = inject(FormBuilder);
  private maestrosService = inject(MaestrosService);
  private auth = inject(AuthService);

  // Los tipos de IVA solo los modifica el administrador
  puedeEditar = this.auth.tieneRol('Admin');

  tipos = signal<TipoIva[]>([]);
  editando = signal<string | null>(null);
  error = signal<string | null>(null);
  guardando = signal(false);

  form = this.fb.nonNullable.group({
    codigoIva: ['', [Validators.required, Validators.maxLength(5)]],
    descripcion: ['', [Validators.required, Validators.maxLength(50)]],
    porcentajeIva: [0, [Validators.required, Validators.min(0), Validators.max(100)]],
    porcentajeRecargo: [0, [Validators.required, Validators.min(0), Validators.max(100)]]
  });

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.maestrosService.getTiposIva().subscribe({
      next: t => this.tipos.set(t),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se han podido cargar los tipos de IVA.'))
    });
  }

  editar(t: TipoIva): void {
    this.editando.set(t.codigoIva);
    this.form.reset({
      codigoIva: t.codigoIva,
      descripcion: t.descripcion,
      porcentajeIva: t.porcentajeIva,
      porcentajeRecargo: t.porcentajeRecargo
    });
    this.form.controls.codigoIva.disable();
    this.error.set(null);
  }

  nuevo(): void {
    this.editando.set(null);
    this.form.reset({ codigoIva: '', descripcion: '', porcentajeIva: 0, porcentajeRecargo: 0 });
    this.form.controls.codigoIva.enable();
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
    const datos = {
      descripcion: v.descripcion,
      porcentajeIva: Number(v.porcentajeIva),
      porcentajeRecargo: Number(v.porcentajeRecargo)
    };
    const codigo = this.editando();
    const peticion = codigo
      ? this.maestrosService.modificarTipoIva(codigo, datos)
      : this.maestrosService.crearTipoIva({ ...datos, codigoIva: v.codigoIva });

    peticion.subscribe({
      next: () => {
        this.guardando.set(false);
        this.nuevo();
        this.cargar();
      },
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeError(e, 'No se ha podido guardar el tipo de IVA.'));
        this.guardando.set(false);
      }
    });
  }

  eliminar(t: TipoIva): void {
    if (!confirm(`¿Eliminar el tipo de IVA ${t.codigoIva}?`)) {
      return;
    }
    this.maestrosService.eliminarTipoIva(t.codigoIva).subscribe({
      next: () => this.cargar(),
      // 409 si lo usan productos o pedidos; 400 si es G
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se ha podido eliminar el tipo de IVA.'))
    });
  }

  invalido(campo: string): boolean {
    const control = this.form.get(campo);
    return !!control && control.invalid && control.touched;
  }
}
