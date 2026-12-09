using Api.Data;
using Api.DTOs.UserDTOs;
using Api.DTOs.UserPermissionsDTOs;
using Api.Interfaces;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Repository;

public class UserPermissionRepository(AppDBContext context) : IUserPermissionRepository
{
    private readonly AppDBContext _context = context;

    public UserPermission CreateUserPermission(CreatePermissionRequest permissionDto)
    {
        return new UserPermission() { DeviceId = permissionDto.DeviceId, UserId = permissionDto.UserId };
    }

    public async Task<List<UserPermission>> GetAllAsync()
    {
        return await _context.UserPermission.ToListAsync();
    }

    public async Task<List<Device?>> GetDevicesByUserIdAsync(int userId)
    {
        var devices = await _context.UserPermission
            .Where(p => p.UserId == userId)
            .Select(p => p.Device)
            .ToListAsync();

        return devices;
    }

    public async Task<List<User?>> GetUsersByDeviceIdAsync(int deviceId)
    {
        var users = await _context.UserPermission
            .Where(p => p.DeviceId == deviceId)
            .Select(p => p.User)
            .ToListAsync();

        return users;
    }
}
