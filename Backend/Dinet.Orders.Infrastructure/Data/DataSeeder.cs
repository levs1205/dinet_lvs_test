using Microsoft.EntityFrameworkCore;
using Dinet.Orders.Domain.Entities;
using System.Security.Cryptography;
using System.Text;

namespace Dinet.Orders.Infrastructure.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(DinetDbContext context)
        {
            await SeedUsuariosAsync(context);
        }

        private static async Task SeedUsuariosAsync(DinetDbContext context)
        {
            if (await context.Users.AnyAsync())
            {
                return; // Ya existen usuarios
            }

            var usuarios = new[]
            {
            new User("admin", HashPassword("admin123"), User.Roles.Admin),
            new User("vendedor1", HashPassword("vendedor123"), User.Roles.Vendedor),
            new User("vendedor2", HashPassword("vendedor123"), User.Roles.Vendedor)
        };

            await context.Users.AddRangeAsync(usuarios);
            await context.SaveChangesAsync();
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "DinetSalt2024"));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}