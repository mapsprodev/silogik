using Silogik.MAPS.Application.Common.Entities;
using Silogik.MAPS.Application.Interfaces;
using Silogik.MAPS.Domain.Entities;
using Silogik.MAPS.Domain.Interfaces;

namespace Silogik.MAPS.Application.Services;

public class SolicitudPrestamoService : ISolicitudPrestamoService
{
    private readonly ISolicitudPrestamoRepository _solicitudPrestamoRepository ;
    private readonly IUserRepository _userRepository ;
    public SolicitudPrestamoService(
        ISolicitudPrestamoRepository solicitudPrestamoRepository,
        IUserRepository userRepository
        ) {
        _solicitudPrestamoRepository = solicitudPrestamoRepository;
        _userRepository = userRepository;
    }
    public async Task<Result<int>> SolicitarPrestamo(int usuarioId, decimal monto, int plazoMeses)
    {
        if (!await _userRepository.ExistsAsync(null, usuarioId)) {

            return Result<int>.Fail(
                            Error.Of(ErrorCode.NotFound, "Usuario no encontrado."));
        }

        var solicitudprestamo = new SolicitudPrestamo()
        {
            Monto = monto,
            UserIdSolicitante = usuarioId,
            PlazoMeses = plazoMeses
        };

       var newId = await _solicitudPrestamoRepository.AddAsync(solicitudprestamo);

        return newId;
    }

    /// <summary>
    /// Devuelve todas las solicitudes de préstamo del usuario indicado.
    /// </summary>
    public async Task<Result<List<SolicitudPrestamo>>> VerEstados(int usuarioId, CancellationToken ct = default)
    {
        if (!await _userRepository.ExistsAsync(null, usuarioId))
        {

            return Result<List<SolicitudPrestamo>>.Fail(
                            Error.Of(ErrorCode.NotFound, "Usuario no encontrado."));
        }

        List<SolicitudPrestamo>? solicitudes;
        try
        {
            solicitudes = await _solicitudPrestamoRepository.GetByUsuarioAsync(usuarioId, ct);
        }
        catch (Exception ex)
        {
            return Result<List<SolicitudPrestamo>>.Fail(
                           Error.Of(ErrorCode.Infrastructure, "Error al consultar solicitudes.",
                               new Dictionary<string, string> { ["exception"] = ex.GetType().Name }));
        }

        return Result<List<SolicitudPrestamo>>.Ok(solicitudes);
    }

}