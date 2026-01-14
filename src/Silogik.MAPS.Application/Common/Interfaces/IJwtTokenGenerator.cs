using Silogik.MAPS.Domain.Entities;

namespace Silogik.MAPS.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}