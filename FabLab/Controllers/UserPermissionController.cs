using Api.Data;
using Api.DTOs.DeviceDTOs;
using Api.DTOs.UserPermissionsDTOs;
using Api.Interfaces;
using Api.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[Route("api/permissions")]
[ApiController]
public class UserPermissionController(AppDBContext context, IUserPermissionRepository upRepository) : ControllerBase
{
    private readonly AppDBContext _context = context;
    private readonly IUserPermissionRepository _upRepository = upRepository;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var permissions = await _upRepository.GetAllAsync();

        return Ok(permissions);
    }

    [HttpGet("by-user-id/{id:int}")]
    public async Task<IActionResult> GetByID([FromRoute] int id)
    {
        var devices = await _upRepository.GetDevicesByUserIdAsync(id);
        if (devices.Count == 0)
        {
            return NotFound();
        }

        return Ok(devices);
    }

    [HttpGet("by-device-id/{id:int}")]
    public async Task<IActionResult> GetUsersByDeviceID([FromRoute] int id)
    {
        var users = await _upRepository.GetUsersByDeviceIdAsync(id);
        if (users.Count == 0)
        {
            return NotFound();
        }

        return Ok(users);
    }

    [HttpPost]
    public async Task<IActionResult> CreateDeviceAsync([FromBody] CreatePermissionRequest request)
    {
        bool userExists = await _context.User.AnyAsync(u => u.Id == request.UserId);
        if (!userExists)
        {
            return BadRequest($"Пользователь с Id = {request.UserId} не найден.");
        }

        bool deviceExists = await _context.Device.AnyAsync(d => d.Id == request.DeviceId);
        if (!deviceExists)
        {
            return BadRequest($"Устройство с Id = {request.DeviceId} не найдено.");
        }
        var permissions = _upRepository.CreateUserPermission(request);
        _context.Add(permissions);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    
}
