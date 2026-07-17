using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Features.Pagos.List.DTO;
using Papa.CitasMedicas.Domain.Common;

namespace Papa.CitasMedicas.Application.Features.Pagos.List
{
    public class ListPagosQuery : PagedRequest, IQuery<Result<PagedResponse<ListPagosResponse>>>;
}
