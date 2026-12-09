using Api.DTOs.DeviceDTOs;
using Api.DTOs.UserPermissionsDTOs;
using Api.Models;
namespace Api.Interfaces;

public interface IUserPermissionRepository
{
    UserPermission CreateUserPermission(CreatePermissionRequest permissionDto);
    Task<List<UserPermission>> GetAllAsync();
    Task<List<Device?>> GetDevicesByUserIdAsync(int userId);
    Task<List<User?>> GetUsersByDeviceIdAsync(int deviceId);
}
