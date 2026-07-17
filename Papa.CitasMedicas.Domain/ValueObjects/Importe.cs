using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Domain.ValueObjects
{
    public class Importe
    {
        public string Moneda { get; init; } = null!;
        public decimal Monto { get; init; }

        private Importe() { }

        private Importe(string moneda, decimal monto)
        {
            Moneda = moneda;
            Monto = monto;
        }

        public static Result<Importe> Crear(string moneda, decimal monto)
        {
            if (string.IsNullOrWhiteSpace(moneda))
                return Result.Failure<Importe>("La moneda no puede estar vacía.");

            if (monto <= 0)
                return Result.Failure<Importe>("El monto no puede ser menor o igual a cero.");

            return Result.Success(new Importe(moneda, monto));
        }

        public static Importe operator +(Importe a, Importe b)
        {
            if (a.Moneda != b.Moneda)
                throw new InvalidOperationException("No se pueden sumar importes de diferentes monedas.");
            return new Importe(a.Moneda, a.Monto + b.Monto);
        }

        public static Importe operator -(Importe a, Importe b)
        {
            if (a.Moneda != b.Moneda)
                throw new InvalidOperationException("No se pueden restar importes de diferentes monedas.");
            return new Importe(a.Moneda, a.Monto - b.Monto);
        }
    }
}
