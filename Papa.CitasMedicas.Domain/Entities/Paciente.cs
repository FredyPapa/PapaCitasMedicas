using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.Events;
using Papa.CitasMedicas.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Domain.Entities
{
    public class Paciente : EntidadBase
    {
        //Atributos
        public DocumentoIdentidad DocumentoIdentidad { get; private set; } = null!;
        public string ApellidoPaterno { get; private set; } = null!;
        public string ApellidoMaterno { get; private set; } = null!;
        public string Nombres { get; private set; } = null!;
        public string? Correo { get; private set; }
        public NumeroCelular NumeroCelular { get; private set; } = null!;

        //Propiedades de Navegación
        private readonly List<Cita> _citas = new();
        public IReadOnlyCollection<Cita> Citas => _citas.AsReadOnly();

        //Constructores
        private Paciente() { }

        private Paciente(
            DocumentoIdentidad documentoIdentidad,
            string apellidoPaterno,
            string apellidoMaterno,
            string nombres,
            string? correo,
            NumeroCelular numeroCelular, 
            string user, 
            string password)
        {
            DocumentoIdentidad = documentoIdentidad;
            ApellidoPaterno = apellidoPaterno;
            ApellidoMaterno = apellidoMaterno;
            Nombres = nombres;
            Correo = correo;
            NumeroCelular = numeroCelular;

            //
            AddDomainEvent(new CreatePacienteDomainEvent(Id,$"{ApellidoPaterno} {ApellidoMaterno}, {Nombres}", user, "Paciente", password, Correo ?? string.Empty));
        }

        //Método de Fábrica (Factory)
        public static Result<Paciente> Crear(
            DocumentoIdentidad documentoIdentidad,
            string apellidoPaterno,
            string apellidoMaterno,
            string nombres,
            string? correo,
            NumeroCelular numeroCelular, 
            string user, 
            string password)
        {
            if (documentoIdentidad is null)
                return Result.Failure<Paciente>("El documento de identidad no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(apellidoPaterno))
                return Result.Failure<Paciente>("El apellido paterno no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(apellidoMaterno))
                return Result.Failure<Paciente>("El apellido materno no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(nombres))
                return Result.Failure<Paciente>("Los nombres no pueden estar vacíos.");

            if (numeroCelular is null)
                return Result.Failure<Paciente>("El número de celular no puede ser nulo.");

            return Result.Success(new Paciente(documentoIdentidad, apellidoPaterno, apellidoMaterno, nombres, correo, numeroCelular, user, password));
        }

        //Actualizar
        public static Result<Paciente> Actualizar(
            Paciente paciente,
            DocumentoIdentidad documentoIdentidad,
            string apellidoPaterno,
            string apellidoMaterno,
            string nombres,
            string? correo,
            NumeroCelular numeroCelular)
        {
            if (documentoIdentidad is null)
                return Result.Failure<Paciente>("El documento de identidad no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(apellidoPaterno))
                return Result.Failure<Paciente>("El apellido paterno no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(apellidoMaterno))
                return Result.Failure<Paciente>("El apellido materno no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(nombres))
                return Result.Failure<Paciente>("Los nombres no pueden estar vacíos.");

            // Como el correo es opcional (nullable en la entidad), solo validamos que no sea vacío o espacios en blanco si se provee.
            if (correo != null && string.IsNullOrWhiteSpace(correo))
                return Result.Failure<Paciente>("El correo no puede estar vacío.");

            if (numeroCelular is null)
                return Result.Failure<Paciente>("El número de celular no puede ser nulo.");

            paciente.DocumentoIdentidad = documentoIdentidad;
            paciente.ApellidoPaterno = apellidoPaterno;
            paciente.ApellidoMaterno = apellidoMaterno;
            paciente.Nombres = nombres;
            paciente.Correo = correo;
            paciente.NumeroCelular = numeroCelular;
            paciente.FechaActualizacion = DateTime.UtcNow;
            paciente.UsuarioActualizacion = 1;

            return Result.Success(paciente);
        }

    }
}
