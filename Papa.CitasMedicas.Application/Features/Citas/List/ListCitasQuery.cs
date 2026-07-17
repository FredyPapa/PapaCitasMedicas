using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Features.Citas.List.DTO;
using Papa.CitasMedicas.Domain.Common;

namespace Papa.CitasMedicas.Application.Features.Citas.List
{
    public class ListCitasQuery : PagedRequest, IQuery<Result<PagedResponse<ListCitasResponse>>>;
}
