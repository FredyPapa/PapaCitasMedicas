using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Features.HorariosAtencion.List.DTO;
using Papa.CitasMedicas.Domain.Common;

namespace Papa.CitasMedicas.Application.Features.HorariosAtencion.List
{
    public class ListHorariosAtencionQuery : PagedRequest, IQuery<Result<PagedResponse<ListHorariosAtencionResponse>>>;
}
