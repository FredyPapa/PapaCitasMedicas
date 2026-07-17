using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Features.Especialidades.List.DTO;
using Papa.CitasMedicas.Domain.Common;

namespace Papa.CitasMedicas.Application.Features.Especialidades.List
{
    public class ListEspecialidadesQuery : PagedRequest, IQuery<Result<PagedResponse<ListEspecialidadesResponse>>>;
}
