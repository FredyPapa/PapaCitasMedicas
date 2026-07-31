using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Infraestructure.Configurations.Authentication.Model
{
    public class JwtOptions
    {
        public string SecretKey { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public string ExpirationMinutes { get; set; } = default!;
    }
}
