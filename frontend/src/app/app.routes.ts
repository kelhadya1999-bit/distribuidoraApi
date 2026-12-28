import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { Inicio } from './features/inicio/inicio';
import { MainLayout } from './layout/main-layout/main-layout';
import { authGuard, adminGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: 'login', component: Login },
  {
    path: '',
    component: MainLayout,
    canActivate: [authGuard],     // el guard protege el diseño y todas sus hijas
    children: [
      { path: '', component: Inicio },
      {
        path: 'productos',
        loadComponent: () => import('./features/productos/producto-list/producto-list').then(m => m.ProductoList)
      },
      {
        path: 'productos/nuevo',
        loadComponent: () => import('./features/productos/producto-form/producto-form').then(m => m.ProductoForm)
      },
      {
        path: 'productos/:codigo',
        loadComponent: () => import('./features/productos/producto-form/producto-form').then(m => m.ProductoForm)
      },
      {
        path: 'clientes',
        loadComponent: () => import('./features/clientes/cliente-list/cliente-list').then(m => m.ClienteList)
      },
      {
        path: 'clientes/nuevo',
        loadComponent: () => import('./features/clientes/cliente-form/cliente-form').then(m => m.ClienteForm)
      },
      {
        path: 'clientes/:codigo',
        loadComponent: () => import('./features/clientes/cliente-form/cliente-form').then(m => m.ClienteForm)
      },
      {
        path: 'pedidos-venta',
        loadComponent: () => import('./features/pedidos-venta/pedido-venta-list/pedido-venta-list').then(m => m.PedidoVentaList)
      },
      {
        path: 'pedidos-venta/nuevo',
        loadComponent: () => import('./features/pedidos-venta/pedido-venta-form/pedido-venta-form').then(m => m.PedidoVentaForm)
      },
      {
        path: 'pedidos-venta/:numero',
        loadComponent: () => import('./features/pedidos-venta/pedido-venta-detalle/pedido-venta-detalle').then(m => m.PedidoVentaDetalle)
      },
      {
        path: 'proveedores',
        loadComponent: () => import('./features/proveedores/proveedor-list/proveedor-list').then(m => m.ProveedorList)
      },
      {
        path: 'proveedores/nuevo',
        loadComponent: () => import('./features/proveedores/proveedor-form/proveedor-form').then(m => m.ProveedorForm)
      },
      {
        path: 'proveedores/:codigo',
        loadComponent: () => import('./features/proveedores/proveedor-form/proveedor-form').then(m => m.ProveedorForm)
      },
      {
        path: 'pedidos-compra',
        loadComponent: () => import('./features/pedidos-compra/pedido-compra-list/pedido-compra-list').then(m => m.PedidoCompraList)
      },
      {
        path: 'pedidos-compra/nuevo',
        loadComponent: () => import('./features/pedidos-compra/pedido-compra-form/pedido-compra-form').then(m => m.PedidoCompraForm)
      },
      {
        path: 'pedidos-compra/:numero',
        loadComponent: () => import('./features/pedidos-compra/pedido-compra-detalle/pedido-compra-detalle').then(m => m.PedidoCompraDetalle)
      },
      {
        path: 'categorias',
        loadComponent: () => import('./features/maestros/categorias/categorias').then(m => m.Categorias)
      },
      {
        path: 'unidades-medida',
        loadComponent: () => import('./features/maestros/unidades-medida/unidades-medida').then(m => m.UnidadesMedida)
      },
      {
        path: 'tipos-iva',
        loadComponent: () => import('./features/maestros/tipos-iva/tipos-iva').then(m => m.TiposIva)
      },
      {
        path: 'usuarios',
        canActivate: [adminGuard],
        loadComponent: () => import('./features/usuarios/usuarios').then(m => m.Usuarios)
      }
    ]
  },
  { path: '**', redirectTo: '' }
];
