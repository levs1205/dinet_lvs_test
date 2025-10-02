using Microsoft.AspNetCore.Mvc;
using MediatR;
using Dinet.Orders.Web.Api.Models;
using Dinet.Orders.Web.Api.Services;
using Dinet.Application.Auth.Queries.ValidateUser;

namespace Dinet.Orders.Web.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IJwtService _jwtService;

        public AuthController(IMediator mediator, IJwtService jwtService)
        {
            _mediator = mediator;
            _jwtService = jwtService;
        }

        /// <summary>
        /// Autentica un usuario y devuelve un token JWT
        /// </summary>
        /// <param name="request">Credenciales de login</param>
        /// <returns>Token de autenticación</returns>
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponse), 200)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var validateResult = await _mediator.Send(new ValidateUserQuery(request.Username, request.Password));

            if (!validateResult.IsSuccess)
            {
                return Unauthorized(new { message = validateResult.Errors?.FirstOrDefault() ?? "Credenciales inválidas" });
            }

            var user = validateResult.Value!;
            var token = _jwtService.GenerateToken(user.Username, user.Role);

            var response = new LoginResponse
            {
                Token = token,
                Username = user.Username,
                Role = user.Role,
                ExpiresAt = DateTime.UtcNow.AddMinutes(60) // Debería coincidir con la configuración
            };

            return Ok(response);
        }

        /// <summary>
        /// Obtiene información del usuario autenticado actual
        /// </summary>
        /// <returns>Información del usuario</returns>
        [HttpGet("me")]
        [Microsoft.AspNetCore.Authorization.Authorize]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        public IActionResult GetCurrentUser()
        {
            var username = User.Identity?.Name;
            var role = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value;

            return Ok(new { username, role });
        }
    }
}