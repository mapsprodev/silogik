using Silogik.MAPS.Application.Common.Interfaces;
using Silogik.MAPS.Application.DTOs;
using Silogik.MAPS.Application.Interfaces;
using Silogik.MAPS.Domain.Entities;
using Silogik.MAPS.Domain.Interfaces;

namespace Silogik.MAPS.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        IUserRepository userRepository, 
        IPasswordHasher passwordHasher, 
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _userRepository.ExistsByEmailAsync(request.Email))
        {
            throw new Exception("El usuario con ese email ya existe.");
        }

        var passwordHash = _passwordHasher.Hash(request.Password);

        var newUser = new User
        {
            Email = request.Email,
            PasswordHash = passwordHash,
            FirstName = request.FirstName,
            LastName = request.LastName,
            RoleId = 2, 
            CreatedAt = DateTime.UtcNow
        };

        var newId = await _userRepository.CreateAsync(newUser);
        newUser.Id = newId;
        
        newUser.Role = new Role { Id = 2, Name = "User" };

        var token = _jwtTokenGenerator.GenerateToken(newUser);

        return new AuthResponse(newUser.Id, newUser.Email, newUser.FirstName!, newUser.LastName!, token);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
        
        if (user is null)
        {
            throw new Exception("Credenciales inválidas.");
        }

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new Exception("Credenciales inválidas.");
        }

        var token = _jwtTokenGenerator.GenerateToken(user);

        return new AuthResponse(user.Id, user.Email, user.FirstName!, user.LastName!, token);
    }
}