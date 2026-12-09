using Api.Models;
namespace Api.DTOs.UserDTOs;

public class UserNameDto
{
    public string Name { get; set; } = string.Empty;
    public string SecondName { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
}
