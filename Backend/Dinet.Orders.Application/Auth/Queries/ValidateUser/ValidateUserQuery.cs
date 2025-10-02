using Dinet.Orders.Application.Common.Interfaces;
using Dinet.Orders.Application.Common.Models;

namespace Dinet.Application.Auth.Queries.ValidateUser
{
    public record ValidateUserQuery(string Username, string Password) : IQuery<Result<ValidatedUserDto>>;

    public class ValidatedUserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}