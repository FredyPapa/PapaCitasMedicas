using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Papa.CitasMedicas.Application.Features.Pacientes.Delete
{
    public class DeletePacienteCommand : ICommand<Result>
    {
        public Guid Id { get; set; }
    }
}
