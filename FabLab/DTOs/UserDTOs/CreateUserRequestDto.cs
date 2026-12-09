namespace Api.DTOs.UserDTOs;

public class CreateUserRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string SecondName { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
