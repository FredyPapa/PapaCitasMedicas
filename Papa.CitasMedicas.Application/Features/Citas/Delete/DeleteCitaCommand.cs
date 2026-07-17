using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.Citas.Delete
{
    public class DeleteCitaCommand : ICommand<Result>
    {
        public Guid Id { get; set; }
    }
}
