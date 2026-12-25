import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ProveedorService } from '../../../core/services/proveedor.service';
import { AuthService } from '../../../core/services/auth.service';
import { REGIMENES_IVA, RegimenIva } from '../../../core/models/cliente.models';
import { mensajeError } from '../../../core/utils/api-error';

@Component({
  selector: 'app-proveedor-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './proveedor-form.html',
  styleUrl: './proveedor-form.scss'
})
export class ProveedorForm implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private proveedorService = inject(ProveedorService);
  private auth = inject(AuthService);

  regimenes = REGIMENES_IVA;
  codigo: string | null = null;
  guardando = signal(false);
  error = signal<string | null>(null);

  puedeEditar = this.auth.tieneRol('Admin', 'Almacen');

  form = this.fb.nonNullable.group({
    codigoProveedor: ['', [Validators.required, Validators.maxLength(20)]],
    nifCif: ['', [Validators.required, Validators.maxLength(15)]],
    razonSocial: ['', [Validators.required, Validators.maxLength(150)]],
    email: ['', [Validators.email, Validators.maxLength(150)]],
    telefono: ['', Validators.maxLength(20)],
    direccion: ['', Validators.maxLength(250)],
    regimenIva: ['General' as RegimenIva],
    activo: [true]
  });

  get esEdicion(): boolean {
    return this.codigo !== null;
  }

  ngOnInit(): void {
    this.codigo = this.route.snapshot.paramMap.get('codigo');

    if (this.esEdicion) {
      this.form.controls.codigoProveedor.disable();

      this.proveedorService.getProveedor(this.codigo!).subscribe({
        next: p => this.form.patchValue({
          ...p,
          email: p.email ?? '',
          telefono: p.telefono ?? '',
          direccion: p.direccion ?? ''
        }),
        error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se ha podido cargar el proveedor.'))
      });
    }

    if (!this.puedeEditar) {
      this.form.disable();
    }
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
      nifCif: v.nifCif,
      razonSocial: v.razonSocial,
      email: v.email || null,
      telefono: v.telefono || null,
      direccion: v.direccion || null,
      regimenIva: v.regimenIva
    };

    const peticion = this.esEdicion
      ? this.proveedorService.modificar(this.codigo!, { ...datos, activo: v.activo })
      : this.proveedorService.crear({ ...datos, codigoProveedor: v.codigoProveedor });

    peticion.subscribe({
      next: () => this.router.navigate(['/proveedores']),
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeError(e, 'No se ha podido guardar el proveedor.'));
        this.guardando.set(false);
      }
    });
  }

  darDeBaja(): void {
    if (!confirm(`¿Dar de baja el proveedor ${this.codigo}?`)) {
      return;
    }
    this.proveedorService.darDeBaja(this.codigo!).subscribe({
      next: () => this.router.navigate(['/proveedores']),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se ha podido dar de baja el proveedor.'))
    });
  }

  invalido(campo: string): boolean {
    const control = this.form.get(campo);
    return !!control && control.invalid && control.touched;
  }
}
