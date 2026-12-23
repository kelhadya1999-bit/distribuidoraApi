import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoginRequest, LoginResponse } from '../models/auth.models';

const CLAVE_SESION = 'distribuidora_sesion';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  // Estado de la sesión (signal): se lee del navegador al arrancar
  private sesion = signal<LoginResponse | null>(this.leerSesionGuardada());

  // Datos públicos de solo lectura para los componentes
  readonly usuario = computed(() => this.sesion());

  login(datos: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${environment.apiUrl}/auth/login`, datos).pipe(
      tap(respuesta => {
        localStorage.setItem(CLAVE_SESION, JSON.stringify(respuesta));
        this.sesion.set(respuesta);
      })
    );
  }

  logout(): void {
    localStorage.removeItem(CLAVE_SESION);
    this.sesion.set(null);
    this.router.navigate(['/login']);
  }

  get token(): string | null {
    return this.haySesionValida() ? this.sesion()!.token : null;
  }

  // Hay sesión y el token no ha caducado
  haySesionValida(): boolean {
    const s = this.sesion();
    return s !== null && new Date(s.expira) > new Date();
  }

  // ¿El usuario tiene alguno de estos roles?
  tieneRol(...roles: string[]): boolean {
    const rolesUsuario = this.sesion()?.roles ?? [];
    return roles.some(rol => rolesUsuario.includes(rol));
  }

  private leerSesionGuardada(): LoginResponse | null {
    const texto = localStorage.getItem(CLAVE_SESION);
    if (!texto) {
      return null;
    }
    try {
      return JSON.parse(texto) as LoginResponse;
    } catch {
      return null;
    }
  }
}
