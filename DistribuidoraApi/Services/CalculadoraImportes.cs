using DistribuidoraApi.Models.Domain;
//Concentra todos los cálculos y redondeos en un solo sitio, y la usarán tanto las ventas como las compras.
//Es static porque no guarda datos ni necesita inyección: solo recibe números y devuelve resultados
namespace DistribuidoraApi.Services
{
    // Datos fiscales de una línea, para calcular el desglose
    public record LineaFiscal(string CodigoIva, decimal BaseImponible, decimal PorcentajeIva, decimal PorcentajeRecargo);

    // Resultado del desglose: una fila por tipo de IVA
    public record DesgloseIva(string CodigoIva, decimal BaseImponible, decimal PorcentajeIva,
                              decimal CuotaIva, decimal PorcentajeRecargo, decimal CuotaRecargo);

    public static class CalculadoraImportes
    {
        // Redondeo al céntimo; el medio céntimo, hacia arriba
        // (por defecto C# usa el redondeo "bancario", que redondea al par)
        public static decimal Redondear(decimal valor)
            => Math.Round(valor, 2, MidpointRounding.AwayFromZero);

        // Porcentajes de IVA y recargo según el régimen del cliente/proveedor
        public static (decimal PorcentajeIva, decimal PorcentajeRecargo) ObtenerPorcentajes(RegimenIva regimen, TipoIva tipoIva)
        {
            return regimen switch
            {
                RegimenIva.General => (tipoIva.PorcentajeIva, 0m),
                RegimenIva.RecargoEquivalencia => (tipoIva.PorcentajeIva, tipoIva.PorcentajeRecargo),
                _ => (0m, 0m)   // Intracomunitario, Exportación, Exento, No sujeto
            };
        }

        // Importes de una línea: bruto, descuento y base imponible
        public static (decimal ImporteBruto, decimal ImporteDescuento, decimal BaseImponible) CalcularLinea(
            decimal cantidad, decimal precioUnitario, decimal porcentajeDescuento)
        {
            var bruto = Redondear(cantidad * precioUnitario);
            var descuento = Redondear(bruto * porcentajeDescuento / 100);
            return (bruto, descuento, bruto - descuento);
        }

        // Desglose por tipo de IVA: las cuotas se calculan sobre la SUMA de bases de cada tipo
        public static List<DesgloseIva> CalcularDesglose(IEnumerable<LineaFiscal> lineas)
        {
            return lineas
                .GroupBy(l => new { l.CodigoIva, l.PorcentajeIva, l.PorcentajeRecargo })
                .Select(grupo =>
                {
                    var baseTotal = grupo.Sum(l => l.BaseImponible);
                    return new DesgloseIva(
                        grupo.Key.CodigoIva,
                        baseTotal,
                        grupo.Key.PorcentajeIva,
                        Redondear(baseTotal * grupo.Key.PorcentajeIva / 100),
                        grupo.Key.PorcentajeRecargo,
                        Redondear(baseTotal * grupo.Key.PorcentajeRecargo / 100));
                })
                .ToList();
        }
    }
}