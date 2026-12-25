import { RegimenIva } from './cliente.models';

export type EstadoPedido = 'Borrador' | 'Confirmado' | 'Completado' | 'Cancelado';

export interface LineaPedido {
  codigoProducto: string;
  nombreProducto: string;
  cantidad: number;
  precioUnitario: number;
  porcentajeDescuento: number;
  importeBruto: number;
  importeDescuento: number;
  baseImponible: number;
  codigoIva: string;
  porcentajeIva: number;
  porcentajeRecargo: number;
}

export interface PedidoImpuesto {
  codigoIva: string;
  baseImponible: number;
  porcentajeIva: number;
  cuotaIva: number;
  porcentajeRecargo: number;
  cuotaRecargo: number;
}

export interface PedidoVenta {
  id: string;
  numero: string;
  fecha: string;
  estado: EstadoPedido;
  codigoCliente: string;
  razonSocialCliente: string;
  regimenIva: RegimenIva;
  observaciones: string | null;
  importeBruto: number;
  importeDescuento: number;
  baseImponible: number;
  cuotaIva: number;
  cuotaRecargo: number;
  importeLiquido: number;
  lineas: LineaPedido[];
  impuestos: PedidoImpuesto[];
}
export interface LineaPedidoAlta {
  codigoProducto: string;
  cantidad: number;
  precioUnitario: number | null;     // null → la API usa el precio del producto
  porcentajeDescuento: number;
}

export interface PedidoVentaAlta {
  codigoCliente: string;
  fecha: string | null;              // null → hoy
  observaciones: string | null;
  lineas: LineaPedidoAlta[];
}
