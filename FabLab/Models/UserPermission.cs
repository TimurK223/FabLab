namespace Api.Models;

public class UserPermission
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }

    public int DeviceId { get; set; }
    public Device? Device { get; set; }
}
