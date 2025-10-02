using Dinet.Orders.Application.Common.Interfaces;
using Dinet.Orders.Application.Common.Models;
using Dinet.Orders.Domain.Interfaces;

namespace Dinet.Application.Auth.Queries.ValidateUser;

public class ValidateUserQueryHandler : IQueryHandler<ValidateUserQuery, Result<ValidatedUserDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHashService _passwordHashService;

    public ValidateUserQueryHandler(IUnitOfWork unitOfWork, IPasswordHashService passwordHashService)
    {
        _unitOfWork = unitOfWork;
        _passwordHashService = passwordHashService;
    }

    public async Task<Result<ValidatedUserDto>> Handle(ValidateUserQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return Result<ValidatedUserDto>.Failure("Usuario y contraseña son requeridos");
            }

            var usuario = await _unitOfWork.Users.GetByUsernameAsync(request.Username.ToLowerInvariant());
            
            if (usuario == null)
            {
                return Result<ValidatedUserDto>.Failure("Credenciales inválidas");
            }

            if (!usuario.CanAccess())
            {
                return Result<ValidatedUserDto>.Failure("Usuario inactivo");
            }

            var isPasswordValid = _passwordHashService.VerifyPassword(request.Password, usuario.PasswordHash);
            
            if (!isPasswordValid)
            {
                return Result<ValidatedUserDto>.Failure("Credenciales inválidas");
            }

            // Registrar último acceso
            usuario.RegisterAccess();
            await _unitOfWork.Users.UpdateAsync(usuario);
            await _unitOfWork.SaveChangesAsync();

            var validatedUser = new ValidatedUserDto
            {
                Id = usuario.Id,
                Username = usuario.Username,
                Role = usuario.Role,
                IsActive = usuario.IsActive
            };

            return Result<ValidatedUserDto>.Success(validatedUser);
        }
        catch (Exception ex)
        {
            return Result<ValidatedUserDto>.Failure($"Error interno: {ex.Message}");
        }
    }
}