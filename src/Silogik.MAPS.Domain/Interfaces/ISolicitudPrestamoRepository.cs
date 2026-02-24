using Silogik.MAPS.Domain.Entities;

namespace Silogik.MAPS.Domain.Interfaces;

public interface ISolicitudPrestamoRepository
{
    Task<int> AddAsync(SolicitudPrestamo solicitudPrestamo);
    Task UpdateAsync(SolicitudPrestamo solicitudPrestamo);
    Task<SolicitudPrestamo?> GetByIdAsync(int SolicitudPrestamoId);
    Task<List<SolicitudPrestamo>?> GetByUsuarioAsync(int UserId, CancellationToken ct = default);
}