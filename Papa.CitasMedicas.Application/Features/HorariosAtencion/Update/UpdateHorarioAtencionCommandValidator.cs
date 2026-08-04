using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.HorariosAtencion.Update
{
    public class UpdateHorarioAtencionCommandValidator : IValidator<UpdateHorarioAtencionCommand>
    {
        public Task<ValidationResult> ValidateAsync(UpdateHorarioAtencionCommand instance, CancellationToken cancellationToken = default)
        {
            var result = new ValidationResult() { IsValid = true };

            if (instance.FechaInicio.Date < DateTime.Today)
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError 
                { 
                    PropertyName = nameof(instance.FechaInicio), 
                    Message = "La fecha de inicio no debe ser menor a la fecha de hoy." 
                });
            }

            if (instance.FechaFin <= instance.FechaInicio)
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError 
                { 
                    PropertyName = nameof(instance.FechaFin), 
                    Message = "La fecha de fin debe ser mayor a la fecha de inicio." 
                });
            }

            return Task.FromResult(result);
        }
    }
}
