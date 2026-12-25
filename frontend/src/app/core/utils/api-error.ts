import { HttpErrorResponse } from '@angular/common/http';

export function mensajeError(e: HttpErrorResponse, porDefecto = 'Se ha producido un error.'): string {
  if (e.status === 0) {
    return 'No se ha podido conectar con el servidor.';
  }
  if (e.status === 403) {
    return 'No tienes permiso para realizar esta acción.';
  }

  // Errores de validación de [ApiController]: { errors: { Campo: ["mensaje"] } }
  const errores = e.error?.errors;
  if (errores) {
    return Object.values(errores).flat().join(' ');
  }

  // Errores de negocio (ProblemDetails): { detail: "mensaje" }
  return e.error?.detail ?? porDefecto;
}
