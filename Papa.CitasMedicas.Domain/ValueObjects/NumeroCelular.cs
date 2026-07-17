using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Domain.ValueObjects
{
    public class NumeroCelular
    {
        public string CodigoPais { get; init; } = null!;
        public string Numero { get; init; } = null!;

        private NumeroCelular() { }

        private NumeroCelular(string codigoPais, string numero)
        {
            CodigoPais = codigoPais;
            Numero = numero;
        }

        public static Result<NumeroCelular> Crear(string codigoPais, string numero)
        {
            //Código Postal
            if (string.IsNullOrWhiteSpace(codigoPais))
                return Result.Failure<NumeroCelular>("El código de país no puede estar vacío.");
            
            //Número de celular
            if (string.IsNullOrWhiteSpace(numero))
                return Result.Failure<NumeroCelular>("El número de celular no puede estar vacío.");

            //
            return Result.Success(new NumeroCelular(codigoPais, numero));
        }
    }
}
