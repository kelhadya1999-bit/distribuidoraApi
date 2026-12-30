using DistribuidoraApi.Validations;

namespace DistribuidoraApi.Tests.Validations
{
    public class ValidationCifDniTests
    {
        [Theory]
        [InlineData("12345678Z")]   // DNI
        [InlineData("X1234567L")]   // NIE
        [InlineData("B12345674")]   // CIF
        public void EsValido_DocumentoCorrecto_DevuelveTrue(string documento)
        {
            // Act
            var resultado = ValidationCifDni.EsValido(documento);

            // Assert
            Assert.True(resultado);
        }

        [Theory]
        [InlineData("12345678A")]   // DNI con letra incorrecta
        [InlineData("X1234567A")]   // NIE con letra incorrecta
        [InlineData("B12345675")]   // CIF con dígito de control incorrecto
        [InlineData("1234567Z")]    // longitud incorrecta
        [InlineData("ABCDEFGHI")]   // formato sin sentido
        public void EsValido_DocumentoIncorrecto_DevuelveFalse(string documento)
        {
            var resultado = ValidationCifDni.EsValido(documento);

            Assert.False(resultado);
        }
    }
}