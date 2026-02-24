using Dapper;
using Silogik.MAPS.Application.Common.Interfaces;
using Silogik.MAPS.Domain.Entities;
using Silogik.MAPS.Domain.Interfaces;
using Silogik.MAPS.Infrastructure.Persistence.Constants;
using Silogik.MAPS.Infrastructure.Persistence.Extensions;
using SolicitudPrestamo = Silogik.MAPS.Domain.Entities.SolicitudPrestamo;

namespace Silogik.MAPS.Infrastructure.Persistence.Repositories;

public class SolicitudPrestamoRepository : ISolicitudPrestamoRepository
{
    private readonly IDbConnectionFactory _dbFactory;

    public SolicitudPrestamoRepository(IDbConnectionFactory dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<int> AddAsync(SolicitudPrestamo solicitudPrestamo)
    {
        using var connection = _dbFactory.CreateConnection();

        var parameters = new
        {
            p_estado = EstadoSolicitudEnum.pendiente,
            p_plazomeses = solicitudPrestamo.PlazoMeses,
            p_useridsolicitante = solicitudPrestamo.UserIdSolicitante,
            p_monto = solicitudPrestamo.Monto
            //p_fechasolicitud = solicitudPrestamo.FechaSolicitud
        };

        var newId = await connection.ExecuteFunctionScalarAsync<int>(
            StoredProcedures.SolicitudPrestamo.Add,
            parameters
        );
        return newId;
    }

    public async Task UpdateAsync(SolicitudPrestamo solicitudPrestamo)
    {
        using var connection = _dbFactory.CreateConnection();

        var parameters = new
        {
            p_estado = solicitudPrestamo.Estado,
            p_useriddecididopor = solicitudPrestamo.UserIdDecididoPor,
            p_solicitudprestamoid = solicitudPrestamo.SolicitudPrestamoId,
            p_motivorechazo = solicitudPrestamo.MotivoRechazo,
            //p_fechadecision = solicitudPrestamo.FechaDecision
        };

        var newId = await connection.ExecuteFunctionScalarAsync<int>(
            StoredProcedures.SolicitudPrestamo.Update,
            parameters
        );
    }

    public async Task<SolicitudPrestamo?> GetByIdAsync(int SolicitudPrestamoId)
    {
        using var connection = _dbFactory.CreateConnection();

        var parameters = new
        {
            p_solicitudprestamoid = SolicitudPrestamoId.ToString()
        };

         var result = await connection.QuerySingleAsync<SolicitudPrestamo>(
           StoredProcedures.SolicitudPrestamo.GetById,
           parameters
       );

        return result;
    }

    public async Task<IEnumerable<SolicitudPrestamo>?> GetByUsuarioAsync(int UserId)
    {
        using var connection = _dbFactory.CreateConnection();

        var parameters = new
        {
            p_userid = UserId.ToString()
        };

        var result = await connection.QueryFunctionAsync<SolicitudPrestamo>(
          StoredProcedures.SolicitudPrestamo.GetByUser,
          parameters
      );

        return result;
    }

    //public async Task<IEnumerable<SolicitudPrestamo>?> GetByUsuarioAsync(int UserId)
    //{
    //    using var connection = _dbFactory.CreateConnection();

    //    var parameters = new
    //    {
    //        p_userid = UserId.ToString()
    //    };

    //    var result = await connection.QueryFunctionAsync<SolicitudPrestamo>(
    //      StoredProcedures.SolicitudPrestamo.GetByUser,
    //      parameters
    //  );

    //    return result;
    //}

    public async Task<List<SolicitudPrestamo>?> GetByUsuarioAsync(int UserId, CancellationToken ct = default)
    {
        using var connection = _dbFactory.CreateConnection();


        var cmd = DapperPostgresExtensions.BuildFunctionCommand(
            functionName: StoredProcedures.SolicitudPrestamo.GetByUser,
            parameters: new { p_userid = UserId.ToString() },
            isTableValued: true,
            cancellationToken: ct);

        // Dapper
        var result = await connection.QueryAsync<SolicitudPrestamo>(cmd);

        return result.ToList();
    }
}