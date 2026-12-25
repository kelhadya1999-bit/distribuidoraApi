export interface Producto {
  id: string;
  codigoProducto: string;
  nombre: string;
  descripcion: string | null;
  precioVenta: number;
  stockActual: number;
  stockMinimo: number;
  activo: boolean;
  codigoCategoria: string;
  codigoMedida: string;
  codigoIva: string;
}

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
