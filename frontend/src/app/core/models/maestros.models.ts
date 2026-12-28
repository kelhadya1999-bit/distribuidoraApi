export interface UnidadMedida {
  id: string;
  codigoMedida: string;
  nombre: string;
}

export interface UnidadMedidaAlta {
  codigoMedida: string;
  nombre: string;
}

export interface TipoIva {
  id: string;
  codigoIva: string;
  descripcion: string;
  porcentajeIva: number;
  porcentajeRecargo: number;
}

export interface TipoIvaAlta {
  codigoIva: string;
  descripcion: string;
  porcentajeIva: number;
  porcentajeRecargo: number;
}

export type TipoIvaModificacion = Omit<TipoIvaAlta, 'codigoIva'>;
