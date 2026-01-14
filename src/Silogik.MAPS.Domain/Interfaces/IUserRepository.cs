using Silogik.MAPS.Domain.Entities;

namespace Silogik.MAPS.Domain.Interfaces;

public interface IUserRepository
{
    // Buscar usuario por email (para el Login)
    Task<User?> GetByEmailAsync(string email);

    // Verificar si existe el email (para validación en Registro)
    Task<bool> ExistsByEmailAsync(string email);

    // Crear usuario y retornar su ID
    Task<int> CreateAsync(User user);
}