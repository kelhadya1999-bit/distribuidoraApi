using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace DistribuidoraApi.Validations
{
    public class ValidationCifDni : ValidationAttribute
    {
        private const string LetrasDni = "TRWAGMYFPDXBNJZSQVHLCKE";
        private const string LetrasControlCif = "JABCDEFGHI";
        
        public ValidationCifDni()
        {
            ErrorMessage = "El NIF/CIF no es válido.";
        }
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // Si viene vacío, que lo controle [Required]
            if (value is not string texto || string.IsNullOrWhiteSpace(texto))
            {
                return ValidationResult.Success;
            }
            //llamar al método de validación
            return EsValido(texto) ? ValidationResult.Success : new ValidationResult(ErrorMessage);
        }
        public static bool EsValido(string valor)
        {
            //formater eliminar espacios y guiones y poner en mayúsculas
            var v = valor.Replace(" ", "").Replace("-", "").ToUpperInvariant();
            if(Regex.IsMatch(v, @"^\d{8}[A-Z]$"))    // DNI: 12345678Z
            {
                return ValidarDni(v);
            }
            if(Regex.IsMatch(v, @"^[XYZ]\d{7}[A-Z]$")) // NIE: X1234567L
            {
              
                return ValidarNie(v);
            }
            if (Regex.IsMatch(v, @"^[ABCDEFGHJNPQRSUVW]\d{7}[0-9A-J]$")) // CIF: B12345674
                return ValidarCif(v);

            return false;
        }

        // DNI: la letra es el resto de dividir el número entre 23
        private static bool ValidarDni(string v)
        {
            var numero = int.Parse(v.Substring(0, 8));
            return v[8] == LetrasDni[numero % 23];
        }

        // NIE: X, Y, Z se sustituyen por 0, 1, 2 y se valida como un DNI
        private static bool ValidarNie(string v)
        {
            var prefijo = v[0] switch
            {
                'X' => "0",
                'Y' => "1",
                _ => "2"
            };
            return ValidarDni(prefijo + v.Substring(1));
        }
        // CIF: letra de tipo + 7 dígitos + control (número o letra)
        private static bool ValidarCif(string v)
        {
            var digitos = v.Substring(1, 7);
            var suma = 0;

            for (var i = 0; i < 7; i++)
            {
                var d = digitos[i] - '0';
                if (i % 2 == 1)
                {
                    suma += d;                      // posiciones pares: se suman tal cual
                }
                else
                {
                    var doble = d * 2;              // posiciones impares: se doblan
                    suma += doble / 10 + doble % 10; // y se suman sus cifras
                }
            }

            var control = (10 - suma % 10) % 10;
            var digitoControl = (char)('0' + control);
            var letraControl = LetrasControlCif[control];

            var tipo = v[0];
            var ultimo = v[8];

            if ("PQRSNW".Contains(tipo)) return ultimo == letraControl;   // siempre letra
            if ("ABEH".Contains(tipo)) return ultimo == digitoControl;    // siempre número
            return ultimo == digitoControl || ultimo == letraControl;     // cualquiera de los dos
        }

    }
}
