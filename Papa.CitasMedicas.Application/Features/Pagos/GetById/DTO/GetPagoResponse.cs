using System;

namespace Papa.CitasMedicas.Application.Features.Pagos.GetById.DTO
{
    public class GetPagoResponse
    {
        public Guid Id { get; set; }
        public Guid CitaId { get; set; }
        public decimal MontoValor { get; set; }
        public string MontoMoneda { get; set; } = string.Empty;
        public DateTime FechaPago { get; set; }
        public bool Confirmado { get; set; }
    }
}
