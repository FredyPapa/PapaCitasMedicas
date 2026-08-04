using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Domain.Entities
{
    public class Pago : EntidadBase
    {
        public Guid CitaId { get; private set; }
        public Cita Cita { get; private set; } = null!;
        public Importe Monto { get; private set; } = null!;
        public DateTime FechaPago { get; private set; }
        public bool Confirmado { get; private set; }

        //Constructores
        private Pago() { }

        private Pago(Guid citaId, Importe monto, DateTime fechaPago, bool confirmado)
        {
            CitaId = citaId;
            Monto = monto;
            FechaPago = fechaPago;
            Confirmado = confirmado;
        }

        //Método de Fábrica (Factory)
        public static Result<Pago> Crear(Guid citaId, Importe monto, DateTime fechaPago, bool confirmado = false)
        {
            if (citaId == Guid.Empty)
                return Result.Failure<Pago>("El ID de la cita es requerido.");

            if (monto is null)
                return Result.Failure<Pago>("El monto del pago es requerido.");

            return Result.Success(new Pago(citaId, monto, fechaPago, confirmado));
        }

        //Actualizar
        public static Result<Pago> Actualizar(Pago pago, Guid citaId, Importe monto, DateTime fechaPago, bool confirmado)
        {
            if (citaId == Guid.Empty)
                return Result.Failure<Pago>("El ID de la cita es requerido.");

            if (monto is null)
                return Result.Failure<Pago>("El monto del pago es requerido.");

            pago.CitaId = citaId;
            pago.Monto = monto;
            pago.FechaPago = fechaPago;
            pago.Confirmado = confirmado;
            pago.FechaActualizacion = DateTime.UtcNow;
            pago.UsuarioActualizacion = 1;

            return Result.Success(pago);
        }

        //Comportamientos
        public Result ConfirmarPago()
        {
            Confirmado = true;
            FechaActualizacion = DateTime.UtcNow;
            UsuarioActualizacion = 1;
            return Result.Success();
        }
    }
}
