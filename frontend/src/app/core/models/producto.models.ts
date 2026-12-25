export interface Producto {
  id: string;
  codigoProducto: string;
  nombre: string;
  descripcion: string | null;
  precioCompra: number;
  precioVenta: number;
  stockActual: number;
  stockMinimo: number;
  activo: boolean;
  codigoCategoria: string;
  codigoMedida: string;
  codigoIva: string;
}
// Lo que se envía al crear (POST)
export interface ProductoAlta {
  codigoProducto: string;
  nombre: string;
  descripcion: string | null;
  precioVenta: number;
  precioCompra: number;
  stockMinimo: number;
  codigoCategoria: string | null;
  codigoMedida: string | null;
  codigoIva: string | null;
}
// Lo que se envía al modificar (PUT): todo menos el código
export type ProductoModificacion = Omit<ProductoAlta, 'codigoProducto'>;


export interface ProductoFiltros {
  buscar?: string;
  codigoCategoria?: string;
  soloActivos?: boolean;
  bajoMinimos?: boolean;
  ordenarPor?: string;
  ascendente?: boolean;
  pagina: number;
  tamanoPagina: number;
}

export interface PagedResult<T> {
  items: T[];
  pagina: number;
  tamanoPagina: number;
  totalRegistros: number;
  totalPaginas: number;
}
