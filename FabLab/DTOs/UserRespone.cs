using System.Runtime.CompilerServices;
using Api.Models;
namespace Api.DTOs;

public sealed record class UserResponseDto
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public required string SecondName { get; init; }
    public required string Surname { get; init; }
    public required string Email { get; init; }
}

public static class UserDtoExtentions 
{
    public static UserResponseDto UserToDto(this User user) =>
        new()
        {
            Code = user.Code,
            Name = user.Name,
            SecondName = user.SecondName,
            Surname = user.Surname,
            Email = user.Email
        };            
}
