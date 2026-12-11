namespace DistribuidoraApi.Models.Domain
{
    public enum RegimenIva
    {
        General,              // IVA según el tipo de cada producto
        RecargoEquivalencia,  // IVA + recargo de equivalencia
        Intracomunitario,     // IVA 0
        Exportacion,          // IVA 0
        Exento,               // IVA 0
    }
}
