using Dinet.Orders.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dinet.Orders.Domain.Entities
{
    public class User: BaseEntity
    {
        public string Username { get; private set; }
        public string PasswordHash { get; private set; }
        public string Role { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime? LastAccess { get; private set; }

        private User() { } // For EF Core

        public User(string username, string passwordHash, string role)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("El nombre de usuario no puede estar vacío", nameof(username));

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("El hash de password no puede estar vacío", nameof(passwordHash));

            if (string.IsNullOrWhiteSpace(role))
                throw new ArgumentException("El rol no puede estar vacío", nameof(role));

            if (!IsValidRole(role))
                throw new ArgumentException($"El rol '{role}' no es válido", nameof(role));

            Username = username.ToLowerInvariant();
            PasswordHash = passwordHash;
            Role = role;
            IsActive = true;
        }

        public void UpdatePassword(string newPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(newPasswordHash))
                throw new ArgumentException("El hash de password no puede estar vacío", nameof(newPasswordHash));

            PasswordHash = newPasswordHash;
            UpdateTimestamp();
        }

        public void ChangeState(bool isActive)
        {
            IsActive = isActive;
            UpdateTimestamp();
        }

        public void UpdateRole(string newRole)
        {
            if (string.IsNullOrWhiteSpace(newRole))
                throw new ArgumentException("El rol no puede estar vacío", nameof(newRole));

            if (!IsValidRole(newRole))
                throw new ArgumentException($"El rol '{newRole}' no es válido", nameof(newRole));

            Role = newRole;
            UpdateTimestamp();
        }

        public void RegisterAccess()
        {
            LastAccess = DateTime.Now; // Cambiar de UtcNow a Now para usar horario local
            UpdateTimestamp();
        }

        public bool CanAccess()
        {
            return IsActive;
        }

        private static bool IsValidRole(string role)
        {
            var validRoles = new[] { "Admin", "Vendedor" };
            return validRoles.Contains(role, StringComparer.OrdinalIgnoreCase);
        }

        public static class Roles
        {
            public const string Admin = "Admin";
            public const string Vendedor = "Vendedor";
        }
    }
}
