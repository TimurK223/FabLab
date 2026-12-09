using Api.Data;
using Api.DTOs.AccessDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
public class AccessController(AppDBContext context) : ControllerBase
{
    private readonly AppDBContext _context = context;

    [HttpPost("check")]
    public async Task<IActionResult> CheckAccess([FromBody] ScanRequestDto request)
    {
        var user = await _context.User
        .Include(u => u.Permissions)
        .FirstOrDefaultAsync(u => u.Code == request.Code);
        
        var deviceId = (await _context.Device
            .FirstOrDefaultAsync(d => d.Name == request.DeviceName))?.Id;

        bool isAllowed = user is not null && user.Permissions.Any(p => p.DeviceId == deviceId);

        return Ok(new {allowed =  isAllowed});
        
    }


}
