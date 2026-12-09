using Api.Models;
namespace Api.DTOs.UserDTOs;

public class UpdateUserDto
{
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? SecondName { get; set; }
    public string? Surname { get; set; }
    public string? Email { get; set; }
    public List<UserPermission>? Permissions { get; set; }
}
