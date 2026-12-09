using Api.DTOs.DeviceDTOs;
using Api.DTOs.UserPermissionsDTOs;
using Api.Models;
namespace Api.Interfaces;

public interface IUserPermissionRepository
{
    Task<Device> CreateUserPermissionAsync(CreatePermissionRequest permissionDto);
    Task<List<Device>> GetAllAsync();
    Task<List<Device>> GetDevicesByUserIdAsync(int userId);
    Task<List<Device>> GetUsersByDeviceIdAsync(int deviceId);
}
