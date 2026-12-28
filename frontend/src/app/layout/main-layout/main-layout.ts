import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

// Opción del menú: texto, ruta y roles que la ven (vacío = todos los usuarios con sesión)
interface OpcionMenu {
  texto: string;
  ruta: string;
  roles: string[];
}

@Component({
  selector: 'app-main-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './main-layout.html',
  styleUrl: './main-layout.scss'
})
export class MainLayout {
  auth = inject(AuthService);

  // Menú móvil abierto o cerrado
  menuAbierto = signal(false);

  private opciones: OpcionMenu[] = [
    { texto: 'Inicio', ruta: '/', roles: [] },
    { texto: 'Productos', ruta: '/productos', roles: [] },
    { texto: 'Clientes', ruta: '/clientes', roles: [] },
    { texto: 'Proveedores', ruta: '/proveedores', roles: [] },
    { texto: 'Pedidos de venta', ruta: '/pedidos-venta', roles: [] },
    { texto: 'Pedidos de compra', ruta: '/pedidos-compra', roles: ['Admin', 'Almacen']},
    { texto: 'Categorías', ruta: '/categorias', roles: [] },
    { texto: 'Unidades', ruta: '/unidades-medida', roles: [] },
    { texto: 'Tipos de IVA', ruta: '/tipos-iva', roles: [] },
    { texto: 'Usuarios', ruta: '/usuarios', roles: ['Admin'] }
  ];

  // Solo las opciones que puede ver el usuario actual
  // (se recalcula solo cuando cambia la sesión, porque depende de un signal)
  opcionesVisibles = computed(() => {
    this.auth.usuario();   // dependencia: si cambia el usuario, se recalcula
    return this.opciones.filter(o => o.roles.length === 0 || this.auth.tieneRol(...o.roles));
  });

  alternarMenu(): void {
    this.menuAbierto.update(abierto => !abierto);
  }

  cerrarMenu(): void {
    this.menuAbierto.set(false);
  }
}
