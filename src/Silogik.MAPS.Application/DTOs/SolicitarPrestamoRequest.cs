namespace Silogik.MAPS.Application.DTOs;

public record SolicitarPrestamoRequest(
    decimal Monto,
    int PlazoMeses
);