using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.Enums;
using Papa.CitasMedicas.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Domain.Entities
{
    public class Cita : EntidadBase
    {
        //Atributos
        public Guid PacienteId { get; private set; }
        public Paciente Paciente { get; private set; } = null!;
        public Guid MedicoId { get; private set; }
        public Medico Medico { get; private set; } = null!;
        public RangoTiempo Horario { get; private set; } = null!;
        public EstadoCita EstadoCita { get; private set; }
        public decimal Costo { get; private set; }

        //Propiedades de Navegación
        private readonly List<Pago> _pagos = new();
        public IReadOnlyCollection<Pago> Pagos => _pagos.AsReadOnly();

        //Constructores
        private Cita() { }

        private Cita(Guid pacienteId, Guid medicoId, RangoTiempo horario, EstadoCita estadoCita, decimal costo)
        {
            PacienteId = pacienteId;
            MedicoId = medicoId;
            Horario = horario;
            EstadoCita = estadoCita;
            Costo = costo;
        }

        //Método de Fábrica (Factory)
        public static Result<Cita> Crear(Guid pacienteId, Guid medicoId, RangoTiempo horario, decimal costo)
        {
            if (pacienteId == Guid.Empty)
                return Result.Failure<Cita>("El paciente es requerido.");

            if (medicoId == Guid.Empty)
                return Result.Failure<Cita>("El médico es requerido.");

            if (horario is null)
                return Result.Failure<Cita>("El horario de la cita es requerido.");

            if (costo < 0)
                return Result.Failure<Cita>("El costo de la cita no puede ser negativo.");

            return Result.Success(new Cita(pacienteId, medicoId, horario, EstadoCita.Programada, costo));
        }

        //Actualizar
        public static Result<Cita> Actualizar(Cita cita, Guid pacienteId, Guid medicoId, RangoTiempo horario, decimal costo)
        {
            if (pacienteId == Guid.Empty)
                return Result.Failure<Cita>("El paciente es requerido.");

            if (medicoId == Guid.Empty)
                return Result.Failure<Cita>("El médico es requerido.");

            if (horario is null)
                return Result.Failure<Cita>("El horario de la cita es requerido.");

            if (costo < 0)
                return Result.Failure<Cita>("El costo de la cita no puede ser negativo.");

            cita.PacienteId = pacienteId;
            cita.MedicoId = medicoId;
            cita.Horario = horario;
            cita.Costo = costo;
            cita.FechaActualizacion = DateTime.UtcNow;
            cita.UsuarioActualizacion = 1;

            return Result.Success(cita);
        }

        //Métodos de Transición de Estado (Comportamientos del Negocio)
        public Result Cancelar()
        {
            if (EstadoCita == EstadoCita.Realizada || EstadoCita == EstadoCita.Ausente)
                return Result.Failure("No se puede cancelar una cita que ya ha sido realizada o marcada como ausente.");

            EstadoCita = EstadoCita.Cancelada;
            FechaActualizacion = DateTime.UtcNow;
            UsuarioActualizacion = 1;
            return Result.Success();
        }

        public Result Realizar()
        {
            if (EstadoCita != EstadoCita.Programada && EstadoCita != EstadoCita.Reprogramada)
                return Result.Failure("Solo se pueden realizar citas programadas o reprogramadas.");

            EstadoCita = EstadoCita.Realizada;
            FechaActualizacion = DateTime.UtcNow;
            UsuarioActualizacion = 1;
            return Result.Success();
        }

        public Result Reprogramar(RangoTiempo nuevoHorario)
        {
            if (nuevoHorario is null)
                return Result.Failure("El nuevo horario es requerido.");

            if (EstadoCita == EstadoCita.Realizada || EstadoCita == EstadoCita.Cancelada || EstadoCita == EstadoCita.Ausente)
                return Result.Failure("No se puede reprogramar una cita realizada, cancelada o ausente.");

            Horario = nuevoHorario;
            EstadoCita = EstadoCita.Reprogramada;
            FechaActualizacion = DateTime.UtcNow;
            UsuarioActualizacion = 1;
            return Result.Success();
        }

        public Result MarcarAusente()
        {
            if (EstadoCita != EstadoCita.Programada && EstadoCita != EstadoCita.Reprogramada)
                return Result.Failure("Solo se pueden marcar como ausente citas programadas o reprogramadas.");

            EstadoCita = EstadoCita.Ausente;
            FechaActualizacion = DateTime.UtcNow;
            UsuarioActualizacion = 1;
            return Result.Success();
        }

        //Comportamiento de Colecciones Encapsuladas
        public Result RegistrarPago(Pago pago)
        {
            if (pago is null)
                return Result.Failure("El pago no puede ser nulo.");

            if (pago.CitaId != Id)
                return Result.Failure("El pago no corresponde a esta cita.");

            _pagos.Add(pago);
            return Result.Success();
        }
    }
}
