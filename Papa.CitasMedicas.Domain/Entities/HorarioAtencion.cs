using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Domain.Entities
{
    public class HorarioAtencion : EntidadBase
    {
        //Atributos
        public Guid MedicoId { get; private set; }
        public Medico Medico { get; private set; } = null!;
        public RangoTiempo Rango { get; private set; } = null!;
        public bool EstaDisponible { get; private set; }

        //Constructores
        private HorarioAtencion() { }

        private HorarioAtencion(Guid medicoId, RangoTiempo rango, bool estaDisponible)
        {
            MedicoId = medicoId;
            Rango = rango;
            EstaDisponible = estaDisponible;
        }

        //Método de Fábrica (Factory)
        public static Result<HorarioAtencion> Crear(Guid medicoId, RangoTiempo rango, bool estaDisponible = true)
        {
            if (medicoId == Guid.Empty)
                return Result.Failure<HorarioAtencion>("El ID del médico es requerido.");

            if (rango is null)
                return Result.Failure<HorarioAtencion>("El rango de tiempo es requerido.");

            return Result.Success(new HorarioAtencion(medicoId, rango, estaDisponible));
        }

        //Actualizar
        public static Result<HorarioAtencion> Actualizar(HorarioAtencion horario, Guid medicoId, RangoTiempo rango, bool estaDisponible)
        {
            if (medicoId == Guid.Empty)
                return Result.Failure<HorarioAtencion>("El ID del médico es requerido.");

            if (rango is null)
                return Result.Failure<HorarioAtencion>("El rango de tiempo es requerido.");

            horario.MedicoId = medicoId;
            horario.Rango = rango;
            horario.EstaDisponible = estaDisponible;
            horario.FechaActualizacion = DateTime.UtcNow;
            horario.UsuarioActualizacion = 1;

            return Result.Success(horario);
        }

        //Comportamientos
        public Result Reservar()
        {
            if (!EstaDisponible)
                return Result.Failure("El horario ya no está disponible.");

            EstaDisponible = false;
            FechaActualizacion = DateTime.UtcNow;
            UsuarioActualizacion = 1;
            return Result.Success();
        }

        public Result Liberar()
        {
            EstaDisponible = true;
            FechaActualizacion = DateTime.UtcNow;
            UsuarioActualizacion = 1;
            return Result.Success();
        }
    }
}
