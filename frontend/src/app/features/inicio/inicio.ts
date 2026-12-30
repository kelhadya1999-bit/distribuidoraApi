import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

interface Modulo {
  titulo: string;
  texto: string;
  ruta: string;
  roles: string[];   // vacío = todos los roles
}

@Component({
  selector: 'app-inicio',
  imports: [RouterLink],
  templateUrl: './inicio.html',
  styleUrl: './inicio.scss'
})
export class Inicio {
  private auth = inject(AuthService);

  //Usa aquí lo mismo que en tu inicio.ts actual para mostrar el email
  email = computed(() => this.auth.usuario()?.email ?? '');

  puedeVender = this.auth.tieneRol('Admin', 'Comercial');

  readonly urlGithub = 'https://github.com/TU_USUARIO/distribuidoraApi';
  readonly urlSwagger = 'https://localhost:7183/swagger';

  tecnologias = [
    'ASP.NET Core 10', 'EF Core', 'SQL Server', 'Identity + JWT',
    'AutoMapper', 'Swagger', 'Angular', 'Bootstrap 5'
  ];

  private todosLosModulos: Modulo[] = [
    {
      titulo: 'Productos y stock', ruta: '/productos', roles: [],
      texto: 'Catálogo con filtros, orden y paginación, stock mínimo y historial de movimientos.'
    },
    {
      titulo: 'Clientes', ruta: '/clientes', roles: [],
      texto: 'Alta y edición con validación de DNI, NIE y CIF, régimen de IVA y baja lógica.'
    },
    {
      titulo: 'Proveedores', ruta: '/proveedores', roles: [],
      texto: 'Los mismos datos que clientes, con su propio régimen de IVA.'
    },
    {
      titulo: 'Pedidos de venta', ruta: '/pedidos-venta', roles: [],
      texto: 'Líneas con descuento, totales calculados y salida de stock al confirmar.'
    },
    {
      titulo: 'Pedidos de compra', ruta: '/pedidos-compra', roles: ['Admin', 'Almacen'],
      texto: 'Precio de compra por defecto y entrada de stock al recibir.'
    },
    {
      titulo: 'Maestros', ruta: '/categorias', roles: [],
      texto: 'Categorías, unidades de medida y tipos de IVA.'
    },
    {
      titulo: 'Usuarios', ruta: '/usuarios', roles: ['Admin'],
      texto: 'Alta de usuarios, asignación de roles y bloqueo de accesos.'
    }
  ];

  // Solo las tarjetas que el usuario puede abrir, igual que el menú
  modulos = this.todosLosModulos.filter(m => m.roles.length === 0 || this.auth.tieneRol(...m.roles));

  roles = [
    { nombre: 'Admin', permisos: 'Todo, incluidos usuarios y tipos de IVA' },
    { nombre: 'Comercial', permisos: 'Clientes y pedidos de venta' },
    { nombre: 'Almacén', permisos: 'Productos, proveedores, compras y servir ventas' },
    { nombre: 'Lector', permisos: 'Solo consulta' }
  ];
}
