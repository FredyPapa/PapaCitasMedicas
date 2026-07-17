using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.Pagos.Update
{
    public class UpdatePagoCommand : ICommand<Result>
    {
        public Guid Id { get; set; }
        public Guid CitaId { get; set; }
        public decimal MontoValor { get; set; }
        public string MontoMoneda { get; set; } = default!;
        public DateTime FechaPago { get; set; }
        public bool Confirmado { get; set; }
    }
}
