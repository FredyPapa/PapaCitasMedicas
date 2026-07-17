using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace Papa.CitasMedicas.Domain.Entities
{
    public class Especialidad : EntidadBase
    {
        public string Descripcion { get; private set; } = null!;

        //Propiedades de Navegación
        private readonly List<Medico> _medicos = new();
        public IReadOnlyCollection<Medico> Medicos => _medicos.AsReadOnly();

        //Constructores
        private Especialidad() { }

        private Especialidad(string descripcion)
        {
            Descripcion = descripcion;
        }

        //Patrón Factory
        public static Result<Especialidad> Crear(string descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                return Result.Failure<Especialidad>("La descripción de la especialidad no puede estar vacía.");

            return Result.Success(new Especialidad(descripcion));
        }

        //Actualizar
        public static Result<Especialidad> Actualizar(Especialidad especialidad, string descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                return Result.Failure<Especialidad>("La descripción de la especialidad no puede estar vacía.");

            especialidad.Descripcion = descripcion;
            especialidad.FechaActualizacion = DateTime.UtcNow;
            especialidad.UsuarioActualizacion = 1;

            return Result.Success(especialidad);
        }
    }
}
