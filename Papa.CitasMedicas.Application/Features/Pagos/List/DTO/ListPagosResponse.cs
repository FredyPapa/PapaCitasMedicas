using System;

namespace Papa.CitasMedicas.Application.Features.Pagos.List.DTO
{
    public class ListPagosResponse
    {
        public Guid Id { get; set; }
        public Guid CitaId { get; set; }
        public decimal MontoValor { get; set; }
        public string MontoMoneda { get; set; } = string.Empty;
        public DateTime FechaPago { get; set; }
        public bool Confirmado { get; set; }
    }
}
