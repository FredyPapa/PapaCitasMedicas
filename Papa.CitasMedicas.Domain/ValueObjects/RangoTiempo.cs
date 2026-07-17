using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Domain.ValueObjects
{
    public class RangoTiempo
    {
        public DateTime Inicio { get; init; }
        public DateTime Fin { get; init; }

        private RangoTiempo() { }

        private RangoTiempo(DateTime inicio, DateTime fin)
        {
            Inicio = inicio;
            Fin = fin;
        }

        public static Result<RangoTiempo> Crear(DateTime inicio, DateTime fin)
        {
            if (fin <= inicio)
                return Result.Failure<RangoTiempo>("La fecha de fin debe ser posterior a la de inicio.");

            return Result.Success(new RangoTiempo(inicio, fin));
        }
    }
}
