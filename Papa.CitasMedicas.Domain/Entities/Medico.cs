using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace Papa.CitasMedicas.Domain.Entities
{
    public class Medico : EntidadBase
    {
        //Atributos
        public DocumentoIdentidad DocumentoIdentidad { get; private set; } = null!;
        public string ApellidoPaterno { get; private set; } = null!;
        public string ApellidoMaterno { get; private set; } = null!;
        public string Nombres { get; private set; } = null!;
        public Guid EspecialidadId { get; private set; }
        public Especialidad Especialidad { get; private set; } = null!;

        //Propiedades de Navegación
        private readonly List<HorarioAtencion> _horariosAtencion = new();
        public IReadOnlyCollection<HorarioAtencion> HorariosAtencion => _horariosAtencion.AsReadOnly();

        private readonly List<Cita> _citas = new();
        public IReadOnlyCollection<Cita> Citas => _citas.AsReadOnly();

        //Constructores
        private Medico() { }

        private Medico(
            DocumentoIdentidad documentoIdentidad,
            string apellidoPaterno,
            string apellidoMaterno,
            string nombres,
            Guid especialidadId)
        {
            DocumentoIdentidad = documentoIdentidad;
            ApellidoPaterno = apellidoPaterno;
            ApellidoMaterno = apellidoMaterno;
            Nombres = nombres;
            EspecialidadId = especialidadId;
        }

        //Método de Fábrica (Factory)
        public static Result<Medico> Crear(
            DocumentoIdentidad documentoIdentidad,
            string apellidoPaterno,
            string apellidoMaterno,
            string nombres,
            Guid especialidadId)
        {
            if (documentoIdentidad is null)
                return Result.Failure<Medico>("El documento de identidad no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(apellidoPaterno))
                return Result.Failure<Medico>("El apellido paterno no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(apellidoMaterno))
                return Result.Failure<Medico>("El apellido materno no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(nombres))
                return Result.Failure<Medico>("Los nombres no pueden estar vacíos.");

            if (especialidadId == Guid.Empty)
                return Result.Failure<Medico>("La especialidad es requerida.");

            return Result.Success(new Medico(documentoIdentidad, apellidoPaterno, apellidoMaterno, nombres, especialidadId));
        }

        //Actualizar
        public static Result<Medico> Actualizar(
            Medico medico,
            DocumentoIdentidad documentoIdentidad,
            string apellidoPaterno,
            string apellidoMaterno,
            string nombres,
            Guid especialidadId)
        {
            if (documentoIdentidad is null)
                return Result.Failure<Medico>("El documento de identidad no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(apellidoPaterno))
                return Result.Failure<Medico>("El apellido paterno no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(apellidoMaterno))
                return Result.Failure<Medico>("El apellido materno no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(nombres))
                return Result.Failure<Medico>("Los nombres no pueden estar vacíos.");

            if (especialidadId == Guid.Empty)
                return Result.Failure<Medico>("La especialidad es requerida.");

            medico.DocumentoIdentidad = documentoIdentidad;
            medico.ApellidoPaterno = apellidoPaterno;
            medico.ApellidoMaterno = apellidoMaterno;
            medico.Nombres = nombres;
            medico.EspecialidadId = especialidadId;
            medico.FechaActualizacion = DateTime.UtcNow;
            medico.UsuarioActualizacion = 1;

            return Result.Success(medico);
        }

        //Métodos de comportamiento (Comportamiento del Agregado)
        public Result AgregarHorarioAtencion(HorarioAtencion horario)
        {
            if (horario is null)
                return Result.Failure("El horario de atención no puede ser nulo.");

            if (horario.MedicoId != Id)
                return Result.Failure("El horario de atención no pertenece a este médico.");

            _horariosAtencion.Add(horario);
            return Result.Success();
        }
    }
}
