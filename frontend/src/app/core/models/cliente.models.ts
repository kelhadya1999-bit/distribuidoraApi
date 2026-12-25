// Mismos valores que el enum RegimenIva de la API (se envían como texto)
export const REGIMENES_IVA = [
  { valor: 'General', texto: 'General' },
  { valor: 'RecargoEquivalencia', texto: 'Recargo de equivalencia' },
  { valor: 'Intracomunitario', texto: 'Intracomunitario' },
  { valor: 'Exportacion', texto: 'Exportación' },
  { valor: 'Exento', texto: 'Exento' },
  { valor: 'NoSujeto', texto: 'No sujeto' }
] as const;

export type RegimenIva = typeof REGIMENES_IVA[number]['valor'];

export interface Cliente {
  id: string;
  codigoCliente: string;
  nifCif: string;
  razonSocial: string;
  email: string | null;
  telefono: string | null;
  direccion: string | null;
  regimenIva: RegimenIva;
  activo: boolean;
}

// POST
export interface ClienteAlta {
  codigoCliente: string;
  nifCif: string;
  razonSocial: string;
  email: string | null;
  telefono: string | null;
  direccion: string | null;
  regimenIva: RegimenIva;
}

// PUT: sin el código, y con el estado (se puede reactivar)
export type ClienteModificacion = Omit<ClienteAlta, 'codigoCliente'> & { activo: boolean };
