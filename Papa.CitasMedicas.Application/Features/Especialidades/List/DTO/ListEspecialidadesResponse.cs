using System;

namespace Papa.CitasMedicas.Application.Features.Especialidades.List.DTO
{
    public class ListEspecialidadesResponse
    {
        public Guid Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }
}
