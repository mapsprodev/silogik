using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Silogik.MAPS.Application.DTOs;
using Silogik.MAPS.Application.Interfaces;

namespace Silogik.MAPS.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var response = await _authService.RegisterAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            // Retornamos 400 Bad Request si falla (ej. email duplicado)
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        try
        {
            var response = await _authService.LoginAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            // Retornamos 401 Unauthorized si fallan las credenciales
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpGet("test-auth")]
    [Authorize]
    public IActionResult TestAuth()
    {
        return Ok(new { message = "¡Autenticación exitosa! Tienes acceso porque enviaste un Token válido." });
    }

    [HttpGet("test-admin")]
    [Authorize(Roles = "Admin")]
    public IActionResult TestAdmin()
    {
        return Ok(new { message = "¡Bienvenido Admin! Tienes permisos elevados." });
    }
}