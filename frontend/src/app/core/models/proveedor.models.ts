import { RegimenIva } from './cliente.models';

export interface Proveedor {
  id: string;
  codigoProveedor: string;
  nifCif: string;
  razonSocial: string;
  email: string | null;
  telefono: string | null;
  direccion: string | null;
  regimenIva: RegimenIva;
  activo: boolean;
}

export interface ProveedorAlta {
  codigoProveedor: string;
  nifCif: string;
  razonSocial: string;
  email: string | null;
  telefono: string | null;
  direccion: string | null;
  regimenIva: RegimenIva;
}

export type ProveedorModificacion = Omit<ProveedorAlta, 'codigoProveedor'> & { activo: boolean };
