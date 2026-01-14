namespace Silogik.MAPS.Application.DTOs;

public record RegisterRequest(
    string FirstName, 
    string LastName, 
    string Email, 
    string Password
);