using System;

namespace Papa.CitasMedicas.Application.Features.Especialidades.GetById.DTO
{
    public class GetEspecialidadResponse
    {
        public Guid Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }
}
