using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Silogik.MAPS.Application.Common.Entities;
using Silogik.MAPS.Application.DTOs;
using Silogik.MAPS.Application.Interfaces;
using Silogik.MAPS.Application.Services;
using System.Security.Claims;

namespace Silogik.MAPS.Api.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Autenticación requerida por defecto
    public class SolicitudesController : ControllerBase
    {
        private readonly ISolicitudPrestamoService _solicitudPrestamoService;
        private readonly IAprobacionService _aprobacionService;

        public SolicitudesController(ISolicitudPrestamoService solicitudPrestamoService, IAprobacionService aprobacionService)
        {
            _solicitudPrestamoService = solicitudPrestamoService;
            _aprobacionService = aprobacionService;
        }

        [HttpPost("solicitar")]
        [ProducesResponseType(typeof(SolicitarPrestamoResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<SolicitarPrestamoResponse>> SolicitarPrestamo([FromBody] SolicitarPrestamoRequest dto,CancellationToken ct)
        {
            try
            {
                var usuarioId = GetUserIdOrFail();
                if (usuarioId == 0) 
                    return Unauthorized(ProblemBody(401, "Unauthorized", "No se pudo determinar el usuario (claim inválido)."));

                var response = await _solicitudPrestamoService.SolicitarPrestamo(usuarioId, dto.Monto, dto.PlazoMeses);
                if (response.IsSuccess)
                {
                    return Ok(new { SolicitudId = response.Value });
                }
                else
                    return BadRequest();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("aprobar")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> AprobarSolicitud(int solicitudId)
        {
            try
            {
                var usuarioId = GetUserIdOrFail();
                if (usuarioId == 0)
                    return Unauthorized(ProblemBody(401, "Unauthorized", "No se pudo determinar el usuario (claim inválido)."));

                var response = await _aprobacionService.AprobarSolicitud(usuarioId, solicitudId);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("rechazar")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> RechazarSolicitud(int solicitudId, string motivo)
        {
            try
            {
                var usuarioId = GetUserIdOrFail();
                if (usuarioId == 0)
                    return Unauthorized(ProblemBody(401, "Unauthorized", "No se pudo determinar el usuario (claim inválido)."));

                var response = await _aprobacionService.RechazarSolicitud(usuarioId, solicitudId, motivo);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet("solicitudes")]
        public async Task<ActionResult> VerEstados(CancellationToken ct)
        {
            try
            {
                var usuarioId = GetUserIdOrFail();
                if (usuarioId == 0)
                    return Unauthorized(ProblemBody(401, "Unauthorized", "No se pudo determinar el usuario (claim inválido)."));

                var response = await _solicitudPrestamoService.VerEstados(usuarioId, ct);

                if (response.IsSuccess)
                {
                    var items = response.Value.ToList();
                    return Ok(new
                    {
                        items,
                        total = items.Count
                    });
                }

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        // ====================== Helpers privados ======================

        /// <summary>
        /// Intenta extraer el Guid del usuario autenticado desde el JWT (sub o NameIdentifier).
        /// Si falla, setea 'unauthorized' con el IActionResult apropiado.
        /// </summary>
        private int GetUserIdOrFail()
        {

            // Revisa ClaimTypes.NameIdentifier y luego "sub".
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            if (!int.TryParse(raw, out var userId))
            {
                return 0;
            }
            return userId;
        }

        /// <summary>
        /// Mapea Error → IActionResult (ProblemDetails con status apropiado).
        /// </summary>
        private IActionResult MapError(Error err)
        {
            var status = err.Code switch
            {
                ErrorCode.Validation => StatusCodes.Status422UnprocessableEntity,
                ErrorCode.NotFound => StatusCodes.Status404NotFound,
                ErrorCode.Forbidden => StatusCodes.Status403Forbidden,
                ErrorCode.DomainRule => StatusCodes.Status409Conflict,
                ErrorCode.Conflict => StatusCodes.Status409Conflict,
                ErrorCode.Infrastructure => StatusCodes.Status503ServiceUnavailable,
                _ => StatusCodes.Status500InternalServerError
            };

            var pd = ProblemBody(status, err.Code.ToString(), err.Message);

            // Adjunta details y traceId como extensiones (útil para depuración)
            if (err.Details is { Count: > 0 })
                pd.Extensions["details"] = err.Details;

            pd.Extensions["traceId"] = HttpContext.TraceIdentifier;

            return StatusCode(status, pd);
        }

        private static ProblemDetails ProblemBody(int status, string title, string detail) =>
            new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail
            };


    }
}
