import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { ClienteService } from '../../../core/services/cliente.service';
import { AuthService } from '../../../core/services/auth.service';
import { Cliente, REGIMENES_IVA } from '../../../core/models/cliente.models';
import { mensajeError } from '../../../core/utils/api-error';

@Component({
  selector: 'app-cliente-list',
  imports: [FormsModule, RouterLink],
  templateUrl: './cliente-list.html',
  styleUrl: './cliente-list.scss'
})
export class ClienteList implements OnInit {
  private clienteService = inject(ClienteService);
  private auth = inject(AuthService);

  puedeEditar = this.auth.tieneRol('Admin', 'Comercial');

  clientes = signal<Cliente[]>([]);
  cargando = signal(false);
  error = signal<string | null>(null);

  // Filtros (signals, para que el computed se recalcule al cambiarlos)
  buscar = signal('');
  soloActivos = signal(true);

  // Lista filtrada en el navegador
  clientesFiltrados = computed(() => {
    const texto = this.buscar().trim().toLowerCase();
    return this.clientes()
      .filter(c => !this.soloActivos() || c.activo)
      .filter(c => !texto
        || c.codigoCliente.toLowerCase().includes(texto)
        || c.razonSocial.toLowerCase().includes(texto)
        || c.nifCif.toLowerCase().includes(texto));
  });

  ngOnInit(): void {
    this.cargando.set(true);
    this.clienteService.getClientes().subscribe({
      next: c => {
        this.clientes.set(c);
        this.cargando.set(false);
      },
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeError(e, 'No se han podido cargar los clientes.'));
        this.cargando.set(false);
      }
    });
  }

  // Texto legible del régimen ("RecargoEquivalencia" → "Recargo de equivalencia")
  textoRegimen(valor: string): string {
    return REGIMENES_IVA.find(r => r.valor === valor)?.texto ?? valor;
  }
}
