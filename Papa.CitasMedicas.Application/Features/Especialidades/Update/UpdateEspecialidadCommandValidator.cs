using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Especialidades.Update
{
    public class UpdateEspecialidadCommandValidator : IValidator<UpdateEspecialidadCommand>
    {
        public Task<ValidationResult> ValidateAsync(UpdateEspecialidadCommand instance, CancellationToken cancellationToken = default)
        {
            var result = new ValidationResult() { IsValid = true };

            if (string.IsNullOrWhiteSpace(instance.Descripcion))
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError 
                { 
                    PropertyName = nameof(instance.Descripcion), 
                    Message = "La descripción es obligatoria." 
                });
            }
            else if (instance.Descripcion.Length > 200)
            {
                result.IsValid = false;
                result.Errors.Add(new ValidationError 
                { 
                    PropertyName = nameof(instance.Descripcion), 
                    Message = "La descripción no debe exceder los 200 caracteres." 
                });
            }

            return Task.FromResult(result);
        }
    }
}
