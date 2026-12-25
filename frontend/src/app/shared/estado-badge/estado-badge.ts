import { Component, computed, input } from '@angular/core';

@Component({
  selector: 'app-estado-badge',
  template: `<span class="badge {{ clase() }}">{{ estado() }}</span>`
})
export class EstadoBadge {
  estado = input.required<string>();

  clase = computed(() => {
    switch (this.estado()) {
      case 'Borrador': return 'bg-secondary';
      case 'Confirmado': return 'bg-primary';
      case 'Completado': return 'bg-success';
      case 'Cancelado': return 'bg-danger';
      default: return 'bg-light text-dark';
    }
  });
}
