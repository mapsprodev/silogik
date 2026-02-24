using Silogik.MAPS.Application.Common.Entities;
using Silogik.MAPS.Domain.Entities;

namespace Silogik.MAPS.Application.Interfaces;

public interface ISolicitudPrestamoService
{
    Task<Result<List<SolicitudPrestamo>>> VerEstados(int usuarioId, CancellationToken ct = default);
    Task<Result<int>> SolicitarPrestamo(int usuarioId, decimal monto, int plazoMeses);
}