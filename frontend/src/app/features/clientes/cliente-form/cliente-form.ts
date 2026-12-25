import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ClienteService } from '../../../core/services/cliente.service';
import { AuthService } from '../../../core/services/auth.service';
import { REGIMENES_IVA, RegimenIva } from '../../../core/models/cliente.models';
import { mensajeError } from '../../../core/utils/api-error';

@Component({
  selector: 'app-cliente-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './cliente-form.html',
  styleUrl: './cliente-form.scss'
})
export class ClienteForm implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private clienteService = inject(ClienteService);
  private auth = inject(AuthService);

  regimenes = REGIMENES_IVA;
  codigo: string | null = null;
  guardando = signal(false);
  error = signal<string | null>(null);

  puedeEditar = this.auth.tieneRol('Admin', 'Comercial');

  form = this.fb.nonNullable.group({
    codigoCliente: ['', [Validators.required, Validators.maxLength(20)]],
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
      this.form.controls.codigoCliente.disable();

      this.clienteService.getCliente(this.codigo!).subscribe({
        next: c => this.form.patchValue({
          ...c,
          email: c.email ?? '',
          telefono: c.telefono ?? '',
          direccion: c.direccion ?? ''
        }),
        error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se ha podido cargar el cliente.'))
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
      email: v.email || null,          // vacío → null (la API valida el formato solo si viene)
      telefono: v.telefono || null,
      direccion: v.direccion || null,
      regimenIva: v.regimenIva
    };

    const peticion = this.esEdicion
      ? this.clienteService.modificar(this.codigo!, { ...datos, activo: v.activo })
      : this.clienteService.crear({ ...datos, codigoCliente: v.codigoCliente });

    peticion.subscribe({
      next: () => this.router.navigate(['/clientes']),
      error: (e: HttpErrorResponse) => {
        // Aquí llegan, entre otros, el NIF/CIF no válido (400) y el NIF o código repetido (409)
        this.error.set(mensajeError(e, 'No se ha podido guardar el cliente.'));
        this.guardando.set(false);
      }
    });
  }

  darDeBaja(): void {
    if (!confirm(`¿Dar de baja el cliente ${this.codigo}?`)) {
      return;
    }
    this.clienteService.darDeBaja(this.codigo!).subscribe({
      next: () => this.router.navigate(['/clientes']),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se ha podido dar de baja el cliente.'))
    });
  }

  invalido(campo: string): boolean {
    const control = this.form.get(campo);
    return !!control && control.invalid && control.touched;
  }
}
