using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Pagos.Update
{
    public class UpdatePagoCommandValidator : IValidator<UpdatePagoCommand>
    {
        public Task<ValidationResult> ValidateAsync(UpdatePagoCommand instance, CancellationToken cancellationToken = default)
        {
            var result = new ValidationResult() { IsValid = true };

            if (instance.MontoValor <= 0)
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError 
                { 
                    PropertyName = nameof(instance.MontoValor), 
                    Message = "El valor del monto debe ser mayor a cero y es obligatorio." 
                });
            }

            if (string.IsNullOrWhiteSpace(instance.MontoMoneda))
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError 
                { 
                    PropertyName = nameof(instance.MontoMoneda), 
                    Message = "La moneda del monto es obligatoria." 
                });
            }

            if (instance.FechaPago == default)
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError 
                { 
                    PropertyName = nameof(instance.FechaPago), 
                    Message = "La fecha de pago es obligatoria." 
                });
            }
            else if (instance.FechaPago.Date < DateTime.Today)
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError 
                { 
                    PropertyName = nameof(instance.FechaPago), 
                    Message = "La fecha de pago no debe ser menor a la fecha de hoy." 
                });
            }

            return Task.FromResult(result);
        }
    }
}
