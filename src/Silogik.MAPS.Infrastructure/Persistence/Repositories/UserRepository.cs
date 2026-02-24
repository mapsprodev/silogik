using Silogik.MAPS.Application.Common.Interfaces;
using Silogik.MAPS.Domain.Entities;
using Silogik.MAPS.Domain.Interfaces;
using Silogik.MAPS.Infrastructure.Persistence.Constants;
using Silogik.MAPS.Infrastructure.Persistence.Extensions;

namespace Silogik.MAPS.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _dbFactory;

    public UserRepository(IDbConnectionFactory dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        using var connection = _dbFactory.CreateConnection();

        var parameters = new { p_email = email };

        var result = await connection.QueryFunctionAsync<User, Role, User>(
            StoredProcedures.Users.GetByEmail,
            (user, role) => { user.Role = role; return user; },
            parameters,
            splitOn: "Id_Role"
        );

        return result.FirstOrDefault();
    }

    public async Task<User?> GetByIdAsync(int usuarioId)
    {
        using var connection = _dbFactory.CreateConnection();

        var parameters = new { p_id = usuarioId };

        var result = await connection.QueryFunctionAsync<User, Role, User>(
            StoredProcedures.Users.GetById,
            (user, role) => { user.Role = role; return user; },
            parameters,
            splitOn: "Id_Role"
        );

        return result.FirstOrDefault();
    }


    public async Task<bool> ExistsAsync(string? email, int? usuarioId)
    {

        using var connection = _dbFactory.CreateConnection();

        var parameters = new { p_email = email, p_usuarioId = usuarioId }; 
        
        var exists = await connection.ExecuteFunctionScalarAsync<bool>(
            StoredProcedures.Users.Exists,
            parameters
        );

        return exists;
    }

    public async Task<int> CreateAsync(User user)
    {
        using var connection = _dbFactory.CreateConnection();
        
        var parameters = new
        {
            p_email = user.Email,
            p_passwordhash = user.PasswordHash,
            p_firstname = user.FirstName,
            p_lastname = user.LastName,
            p_roleid = user.RoleId,
        };

        var newId = await connection.ExecuteFunctionScalarAsync<int>(
            StoredProcedures.Users.Create,
            parameters
        );

        return newId;
    }

}