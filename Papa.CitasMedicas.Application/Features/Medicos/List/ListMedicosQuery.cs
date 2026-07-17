using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Features.Medicos.List.DTO;
using Papa.CitasMedicas.Domain.Common;

namespace Papa.CitasMedicas.Application.Features.Medicos.List
{
    public class ListMedicosQuery : PagedRequest, IQuery<Result<PagedResponse<ListMedicosResponse>>>;
}
