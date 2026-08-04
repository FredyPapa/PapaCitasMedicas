using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Medicos.Create
{
    public class CreateMedicoCommandValidator : IValidator<CreateMedicoCommand>
    {
        public Task<ValidationResult> ValidateAsync(CreateMedicoCommand instance, CancellationToken cancellationToken = default)
        {
            var result = new ValidationResult() { IsValid = true };

            if (instance.DocumentoTipo != "DNI" && instance.DocumentoNumero != null && instance.DocumentoNumero.Length != 9)
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError { PropertyName = nameof(instance.DocumentoTipo), Message = $"El tipo de documento CE y Pasaporte debe tener 9 dígitos [{instance.DocumentoNumero.Length}]." });
            }

            if (instance.DocumentoTipo == "DNI" && instance.DocumentoNumero != null && instance.DocumentoNumero.Length != 8)
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError { PropertyName = nameof(instance.DocumentoNumero), Message = $"El numero de documento para DNI debe tener 8 dígitos [{instance.DocumentoNumero.Length}]." });
            }

            if (instance.ApellidoPaterno != null && instance.ApellidoPaterno.Length > 50)
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError { PropertyName = nameof(instance.ApellidoPaterno), Message = "El apellido paterno no debe exceder los 50 caracteres." });
            }

            if (instance.ApellidoMaterno != null && instance.ApellidoMaterno.Length > 50)
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError { PropertyName = nameof(instance.ApellidoMaterno), Message = "El apellido materno no debe exceder los 50 caracteres." });
            }

            if (instance.Nombres != null && instance.Nombres.Length > 150)
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError { PropertyName = nameof(instance.Nombres), Message = "Los nombres no deben exceder los 150 caracteres." });
            }

            return Task.FromResult(result);
        }
    }
}
