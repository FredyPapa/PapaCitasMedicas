using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Domain.Entities;
using Papa.CitasMedicas.Infraestructure.Configurations.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Infraestructure.Adapters.Repositories
{
    public class HorarioAtencionRepository(CitasMedicasDbContext context) : BaseRepository<HorarioAtencion>(context), IHorarioAtencionRepository
    {
    }
}
