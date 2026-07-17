using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Common.Utils
{
    public static class Helpers
    {
        public static Result<int> CalculateTotalPages(int totalRows, int pageSize)
        {
            if (pageSize <= 0)
                return Result.Failure<int>("El tamaño de página debe ser mayor que 0.");

            return Result.Success((int)Math.Ceiling((double)totalRows / pageSize));
        }
    }
}
