using DistribuidoraApi.Models.Domain;
using DistribuidoraApi.Services;

namespace DistribuidoraApi.Tests.Services
{
    public class CalculadoraImportesTests
    {
        // ─────────────────────────────────────────────
        // Redondear
        // ─────────────────────────────────────────────

        // decimal no se puede poner en [InlineData], por eso se usa TheoryData
        public static TheoryData<decimal, decimal> CasosRedondeo => new()
        {
            { 2.345m, 2.35m },    // medio céntimo → arriba (el bancario daría 2,34)
            { 0.125m, 0.13m },    // ídem (el bancario daría 0,12)
            { 2.344m, 2.34m },    // por debajo del medio → abajo
            { 2.355m, 2.36m },
            { -2.345m, -2.35m },  // en negativos se aleja del cero
            { 10m, 10m }
        };

        [Theory]
        [MemberData(nameof(CasosRedondeo))]
        public void Redondear_Valor_RedondeaAlCentimoAwayFromZero(decimal valor, decimal esperado)
        {
            var resultado = CalculadoraImportes.Redondear(valor);

            Assert.Equal(esperado, resultado);
        }

        // ─────────────────────────────────────────────
        // CalcularLinea
        // ─────────────────────────────────────────────

        // cantidad, precio, % dto → bruto, descuento, base
        public static TheoryData<decimal, decimal, decimal, decimal, decimal, decimal> CasosLinea => new()
        {
            { 3m, 12.50m, 0m,   37.50m, 0m,    37.50m },   // sin descuento
            { 3m, 12.50m, 10m,  37.50m, 3.75m, 33.75m },   // 10 % de descuento
            { 1.5m, 2.99m, 0m,  4.49m,  0m,    4.49m },    // cantidad decimal (kg): 4,485 → 4,49
            { 3m, 0.333m, 15m,  1.00m,  0.15m, 0.85m },    // el bruto se redondea antes del descuento
            { 2m, 50m, 100m,    100m,   100m,  0m }        // descuento total
        };

        [Theory]
        [MemberData(nameof(CasosLinea))]
        public void CalcularLinea_DatosDeLinea_DevuelveBrutoDescuentoYBase(
            decimal cantidad, decimal precio, decimal descuento,
            decimal brutoEsperado, decimal descuentoEsperado, decimal baseEsperada)
        {
            var (bruto, importeDescuento, baseImponible) =
                CalculadoraImportes.CalcularLinea(cantidad, precio, descuento);

            Assert.Equal(brutoEsperado, bruto);
            Assert.Equal(descuentoEsperado, importeDescuento);
            Assert.Equal(baseEsperada, baseImponible);
        }

        [Fact]
        public void CalcularLinea_SiempreCumple_BaseIgualABrutoMenosDescuento()
        {
            var (bruto, descuento, baseImponible) = CalculadoraImportes.CalcularLinea(7m, 13.37m, 12.5m);

            Assert.Equal(bruto - descuento, baseImponible);
        }

        // ─────────────────────────────────────────────
        // ObtenerPorcentajes
        // ─────────────────────────────────────────────

        private static TipoIva TipoGeneral() => new TipoIva
        {
            CodigoIva = "G",
            Descripcion = "General",
            PorcentajeIva = 21m,
            PorcentajeRecargo = 5.2m
        };

        // Los decimales van como double en [InlineData] y se convierten en el test
        [Theory]
        [InlineData(RegimenIva.General, 21.0, 0.0)]
        [InlineData(RegimenIva.RecargoEquivalencia, 21.0, 5.2)]
        [InlineData(RegimenIva.Intracomunitario, 0.0, 0.0)]
        [InlineData(RegimenIva.Exportacion, 0.0, 0.0)]
        [InlineData(RegimenIva.Exento, 0.0, 0.0)]
        public void ObtenerPorcentajes_SegunRegimen_DevuelveIvaYRecargo(
            RegimenIva regimen, double ivaEsperado, double recargoEsperado)
        {
            var (iva, recargo) = CalculadoraImportes.ObtenerPorcentajes(regimen, TipoGeneral());

            Assert.Equal((decimal)ivaEsperado, iva);
            Assert.Equal((decimal)recargoEsperado, recargo);
        }

        // ─────────────────────────────────────────────
        // CalcularDesglose
        // ─────────────────────────────────────────────

        [Fact]
        public void CalcularDesglose_VariosTipos_AgrupaPorTipoDeIva()
        {
            var lineas = new List<LineaFiscal>
            {
                new("G", 10.00m, 21m, 0m),
                new("G", 20.00m, 21m, 0m),
                new("G", 0.05m, 21m, 0m),
                new("R", 50.00m, 10m, 0m)
            };

            var desglose = CalculadoraImportes.CalcularDesglose(lineas);

            Assert.Equal(2, desglose.Count);
            // G: base 30,05 → cuota 6,3105 → 6,31
            Assert.Contains(new DesgloseIva("G", 30.05m, 21m, 6.31m, 0m, 0m), desglose);
            // R: base 50 → cuota 5,00
            Assert.Contains(new DesgloseIva("R", 50.00m, 10m, 5.00m, 0m, 0m), desglose);
        }

        [Fact]
        public void CalcularDesglose_CuotaSobreSumaDeBases_NoLineaALinea()
        {
            // Tres líneas de 0,07 € al 21 %:
            //  - línea a línea: 0,0147 → 0,01 × 3 = 0,03  (incorrecto)
            //  - sobre la suma: 0,21 × 21 % = 0,0441 → 0,04 (correcto)
            var lineas = new List<LineaFiscal>
            {
                new("G", 0.07m, 21m, 0m),
                new("G", 0.07m, 21m, 0m),
                new("G", 0.07m, 21m, 0m)
            };

            var desglose = CalculadoraImportes.CalcularDesglose(lineas);

            var fila = Assert.Single(desglose);
            Assert.Equal(0.21m, fila.BaseImponible);
            Assert.Equal(0.04m, fila.CuotaIva);
        }

        [Fact]
        public void CalcularDesglose_ConRecargo_CalculaCuotaDeRecargo()
        {
            var lineas = new List<LineaFiscal> { new("G", 100m, 21m, 5.2m) };

            var desglose = CalculadoraImportes.CalcularDesglose(lineas);

            var fila = Assert.Single(desglose);
            Assert.Equal(21.00m, fila.CuotaIva);
            Assert.Equal(5.20m, fila.CuotaRecargo);
        }

        [Fact]
        public void CalcularDesglose_SinLineas_DevuelveListaVacia()
        {
            var desglose = CalculadoraImportes.CalcularDesglose(new List<LineaFiscal>());

            Assert.Empty(desglose);
        }
    }
}