using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Papa.CitasMedicas.Application.Common.Model.Auth
{
    public class User
    {
        public string UserName { get; private set; }
        public string Role { get; private set; }
        public string PasswordHash { get; private set; }
        public string PacienteFullName { get; private set; }
        public string Email { get; private set; }
        public Guid PacienteId { get; private set; }
        public string Id { get; private set; }

        private User(string userName, string passwordHash, string fullName, string email, Guid pacienteId, string id, string role)
        {
            UserName = userName;
            PasswordHash = passwordHash;
            PacienteFullName = fullName;
            Email = email;
            PacienteId = pacienteId;
            Id = id;
            Role = role;
        }

        public static Result<User> Crear(string userName, string passwordHash, string fullName, string email, Guid pacienteId, string id, string role)
        {
            return Result.Success(new User(userName, passwordHash, fullName, email, pacienteId, id, role));
        }
    }
}
