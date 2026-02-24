using Silogik.MAPS.Application.Common.Entities;
using Silogik.MAPS.Application.Interfaces;
using Silogik.MAPS.Domain.Entities;
using Silogik.MAPS.Domain.Interfaces;

namespace Silogik.MAPS.Application.Services
{
    public class AprobacionService : IAprobacionService
    {
        private readonly ISolicitudPrestamoRepository _solicitudPrestamoRepository;
        private readonly IUserRepository _userRepository;
        public AprobacionService(ISolicitudPrestamoRepository solicitudPrestamoRepository,
        IUserRepository userRepository
        )
        {
            _solicitudPrestamoRepository = solicitudPrestamoRepository;
            _userRepository = userRepository;
        }
        public async Task<Result> AprobarSolicitud(int usuarioAdminId, int SolicitudPrestamoId, CancellationToken ct = default)
        {
            if (await _userRepository.ExistsAsync(null, usuarioAdminId))
            {
                return Result.Fail(Error.Of(ErrorCode.NotFound, "Usuario no encontrado."));
            }

            var solicitudprestamo = new SolicitudPrestamo()
            {
                SolicitudPrestamoId = SolicitudPrestamoId,
                UserIdDecididoPor = usuarioAdminId,
            };

            try
            {
                await _solicitudPrestamoRepository.UpdateAsync(solicitudprestamo);
            }
            catch (Exception ex)
            {
                // Mapeo conservador a Infrastructure; registra el ex en logs
                return Result.Fail(
                    Error.Of(ErrorCode.Infrastructure, "Error al aprobar la solicitud.",
                        new Dictionary<string, string> { ["exception"] = ex.GetType().Name }));
            }

            return Result.Ok();
        }

        public async Task<Result> RechazarSolicitud(int usuarioAdminId, int SolicitudPrestamoId, string motivo, CancellationToken ct = default)
        {
            if (await _userRepository.ExistsAsync(null, usuarioAdminId))
            {
                return Result.Fail(Error.Of(ErrorCode.NotFound, "Usuario no encontrado."));
            }

            var solicitudprestamo = new SolicitudPrestamo()
            {
                SolicitudPrestamoId = SolicitudPrestamoId,
                UserIdDecididoPor = usuarioAdminId,
                MotivoRechazo = motivo,
            };

            try
            {
                await _solicitudPrestamoRepository.UpdateAsync(solicitudprestamo);
            }
            catch (Exception ex)
            {
                // Mapeo conservador a Infrastructure; registra el ex en logs
                return Result.Fail(
                    Error.Of(ErrorCode.Infrastructure, "Error al aprobar la solicitud.",
                        new Dictionary<string, string> { ["exception"] = ex.GetType().Name }));
            }

            return Result.Ok();
        } 
    }
}
