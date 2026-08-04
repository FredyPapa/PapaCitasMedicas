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

            if (!string.IsNullOrWhiteSpace(instance.Correo))
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(instance.Correo, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
                {
                    result.IsValid = false;
                    result.Errors.Add(new ValidationError { PropertyName = nameof(instance.Correo), Message = "El formato del correo electrónico no es válido." });
                }
            }

            if (string.IsNullOrWhiteSpace(instance.CelularCodigoPais))
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError { PropertyName = nameof(instance.CelularCodigoPais), Message = "El código de país del celular es obligatorio." });
            }
            else
            {
                if (instance.CelularCodigoPais.Length > 5)
                {
                    result.IsValid = false;
                    result.Errors.Add(new ValidationError { PropertyName = nameof(instance.CelularCodigoPais), Message = "El código de país del celular no debe exceder los 5 caracteres." });
                }
                if (!System.Text.RegularExpressions.Regex.IsMatch(instance.CelularCodigoPais, @"^\+?[0-9]+$"))
                {
                    result.IsValid = false;
                    result.Errors.Add(new ValidationError { PropertyName = nameof(instance.CelularCodigoPais), Message = "El código de país del celular solo debe contener números y opcionalmente iniciar con el signo '+'." });
                }
            }

            if (string.IsNullOrWhiteSpace(instance.CelularNumero))
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError { PropertyName = nameof(instance.CelularNumero), Message = "El número de celular es obligatorio." });
            }
            else
            {
                if (instance.CelularNumero.Length > 15)
                {
                    result.IsValid = false;
                    result.Errors.Add(new ValidationError { PropertyName = nameof(instance.CelularNumero), Message = "El número de celular no debe exceder los 15 dígitos." });
                }
                if (!System.Text.RegularExpressions.Regex.IsMatch(instance.CelularNumero, @"^[0-9]+$"))
                {
                    result.IsValid = false;
                    result.Errors.Add(new ValidationError { PropertyName = nameof(instance.CelularNumero), Message = "El número de celular solo debe contener números." });
                }
            }

            return Task.FromResult(result);
        }
    }
}
