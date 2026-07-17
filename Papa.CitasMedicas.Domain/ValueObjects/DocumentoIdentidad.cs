using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Domain.ValueObjects
{
    public class DocumentoIdentidad
    {
        public string Tipo { get; init; } = null!;
        public string Numero { get; init; } = null!;

        private DocumentoIdentidad() { }

        private DocumentoIdentidad(string tipo, string numero)
        {
            Tipo = tipo;
            Numero = numero;
        }

        public static Result<DocumentoIdentidad> Crear(string tipo, string numero)
        {
            if (string.IsNullOrWhiteSpace(tipo))
                return Result.Failure<DocumentoIdentidad>("El tipo de documento no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(numero))
                return Result.Failure<DocumentoIdentidad>("El número de documento no puede estar vacío.");

            return Result.Success(new DocumentoIdentidad(tipo, numero));
        }
    }
}
