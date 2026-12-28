import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { UsuarioService } from '../../core/services/usuario.service';
import { Usuario } from '../../core/models/usuario.models';
import { mensajeError } from '../../core/utils/api-error';

@Component({
  selector: 'app-usuarios',
  imports: [ReactiveFormsModule],
  templateUrl: './usuarios.html',
  styleUrl: './usuarios.scss'
})
export class Usuarios implements OnInit {
  private fb = inject(FormBuilder);
  private usuarioService = inject(UsuarioService);

  usuarios = signal<Usuario[]>([]);
  rolesDisponibles = signal<string[]>([]);
  rolesSeleccionados = signal<string[]>([]);
  editando = signal<Usuario | null>(null);   // null = alta
  error = signal<string | null>(null);
  guardando = signal(false);
  intentado = signal(false);                 // para mostrar el error de roles tras pulsar Guardar

  form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]]
  });

  ngOnInit(): void {
    this.cargar();
    this.usuarioService.getRoles().subscribe({
      next: r => this.rolesDisponibles.set(r),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se han podido cargar los roles.'))
    });
  }

  cargar(): void {
    this.usuarioService.getUsuarios().subscribe({
      next: u => this.usuarios.set(u),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, 'No se han podido cargar los usuarios.'))
    });
  }

  rolMarcado(rol: string): boolean {
    return this.rolesSeleccionados().includes(rol);
  }

  alternarRol(rol: string): void {
    this.rolesSeleccionados.update(roles =>
      roles.includes(rol) ? roles.filter(r => r !== rol) : [...roles, rol]
    );
  }

  editar(u: Usuario): void {
    this.editando.set(u);
    this.form.reset({ email: u.email, password: '' });
    this.form.controls.email.disable();      // al editar solo se cambian los roles
    this.form.controls.password.disable();
    this.rolesSeleccionados.set([...u.roles]);
    this.intentado.set(false);
    this.error.set(null);
  }

  nuevo(): void {
    this.editando.set(null);
    this.form.reset({ email: '', password: '' });
    this.form.controls.email.enable();
    this.form.controls.password.enable();
    this.rolesSeleccionados.set([]);
    this.intentado.set(false);
    this.error.set(null);
  }

  guardar(): void {
    this.intentado.set(true);
    if (this.form.invalid || this.rolesSeleccionados().length === 0) {
      this.form.markAllAsTouched();
      return;
    }
    this.guardando.set(true);
    this.error.set(null);

    const roles = this.rolesSeleccionados();
    const usuario = this.editando();
    const peticion = usuario
      ? this.usuarioService.cambiarRoles(usuario.id, roles)
      : this.usuarioService.crear({ ...this.form.getRawValue(), roles });

    peticion.subscribe({
      next: () => {
        this.guardando.set(false);
        this.nuevo();
        this.cargar();
      },
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeError(e, 'No se ha podido guardar el usuario.'));
        this.guardando.set(false);
      }
    });
  }

  alternarBloqueo(u: Usuario): void {
    const accion = u.bloqueado ? 'desbloquear' : 'bloquear';
    if (!confirm(`¿Seguro que quieres ${accion} a ${u.email}?`)) {
      return;
    }
    const peticion = u.bloqueado
      ? this.usuarioService.desbloquear(u.id)
      : this.usuarioService.bloquear(u.id);

    peticion.subscribe({
      next: () => this.cargar(),
      error: (e: HttpErrorResponse) => this.error.set(mensajeError(e, `No se ha podido ${accion} el usuario.`))
    });
  }

  invalido(campo: string): boolean {
    const control = this.form.get(campo);
    return !!control && control.invalid && control.touched;
  }
}
