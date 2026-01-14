namespace Silogik.MAPS.Application.DTOs;

public record AuthResponse(
    int Id, 
    string Email, 
    string FirstName, 
    string LastName, 
    string Token
);