import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { ProveedorService } from '../../../core/services/proveedor.service';
import { AuthService } from '../../../core/services/auth.service';
import { Proveedor } from '../../../core/models/proveedor.models';
import { REGIMENES_IVA } from '../../../core/models/cliente.models';
import { mensajeError } from '../../../core/utils/api-error';

@Component({
  selector: 'app-proveedor-list',
  imports: [FormsModule, RouterLink],
  templateUrl: './proveedor-list.html',
  styleUrl: './proveedor-list.scss'
})
export class ProveedorList implements OnInit {
  private proveedorService = inject(ProveedorService);
  private auth = inject(AuthService);

  puedeEditar = this.auth.tieneRol('Admin', 'Almacen');

  proveedores = signal<Proveedor[]>([]);
  cargando = signal(false);
  error = signal<string | null>(null);

  buscar = signal('');
  soloActivos = signal(true);

  proveedoresFiltrados = computed(() => {
    const texto = this.buscar().trim().toLowerCase();
    return this.proveedores()
      .filter(p => !this.soloActivos() || p.activo)
      .filter(p => !texto
        || p.codigoProveedor.toLowerCase().includes(texto)
        || p.razonSocial.toLowerCase().includes(texto)
        || p.nifCif.toLowerCase().includes(texto));
  });

  ngOnInit(): void {
    this.cargando.set(true);
    this.proveedorService.getProveedores().subscribe({
      next: p => {
        this.proveedores.set(p);
        this.cargando.set(false);
      },
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeError(e, 'No se han podido cargar los proveedores.'));
        this.cargando.set(false);
      }
    });
  }

  textoRegimen(valor: string): string {
    return REGIMENES_IVA.find(r => r.valor === valor)?.texto ?? valor;
  }
}
