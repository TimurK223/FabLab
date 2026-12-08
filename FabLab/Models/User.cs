using System.Globalization;

namespace Api.Models;

public class User
{
    public int Id { get; set; }
    public int Code { get; set;  }
    public string Name { get; set; } = string.Empty;
    public string SecondName { get; set; } = string.Empty;
    public string Surname {  get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<UserPermission> Permissions { get; set; } = new();
}
