using Silogik.MAPS.Application.Common.Entities;

namespace Silogik.MAPS.Application.Interfaces
{
    public interface IAprobacionService
    {
        Task<Result> AprobarSolicitud(int usuarioAdminId, int SolicitudPrestamoId, CancellationToken ct = default);
        Task<Result> RechazarSolicitud(int usuarioAdminId, int SolicitudPrestamoId,string motivo, CancellationToken ct = default);
    }
}
