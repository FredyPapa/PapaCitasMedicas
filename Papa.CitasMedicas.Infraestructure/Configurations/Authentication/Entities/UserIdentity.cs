using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Papa.CitasMedicas.Infraestructure.Configurations.Authentication.Entities
{
    public class UserIdentity : IdentityUser
    {
        public Guid PacienteId { get; set; }

        [StringLength(150)]
        public string PacienteFullName { get; set; } = default!;
    }
}
