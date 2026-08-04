using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Features.Pacientes.Create
{
    public class CreatePacienteCommandValidator : IValidator<CreatePacienteCommand>
    {
        public Task<ValidationResult> ValidateAsync(CreatePacienteCommand instance, CancellationToken cancellationToken = default)
        {
            var result = new ValidationResult() { IsValid = true };

            if (instance.DocumentoTipo != "DNI" && instance.DocumentoNumero.Length != 9)
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError { PropertyName = nameof(instance.DocumentoTipo), Message = $"El tipo de documento CE y Pasaporte debe tener 9 dígitos [{instance.DocumentoNumero.Length}]." });
            }

            if (instance.DocumentoTipo == "DNI" && instance.DocumentoNumero.Length != 8)
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError { PropertyName = nameof(instance.DocumentoNumero), Message = $"El numero de documento para DNI debe tener 8 dígitos [{instance.DocumentoNumero.Length}]." });
            }

            return Task.FromResult(result);
        }
    }
}
