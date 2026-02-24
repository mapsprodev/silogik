using Silogik.MAPS.Domain.Entities;

namespace Silogik.MAPS.Application.DTOs
{
    public record SolicitudPrestamoRequest(
        int UsuarioId,
        decimal Monto,
        int PlazoMeses
    );
}
