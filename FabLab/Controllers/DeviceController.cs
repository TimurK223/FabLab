using Api.Data;
using Api.DTOs.DeviceDTOs;
using Api.Interfaces;
using Api.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/devices")]
[ApiController]

public class DeviceController : ControllerBase
{
    private readonly AppDBContext _context;
    private readonly IDeviceRepository _deviceRepository;
    public DeviceController(AppDBContext context, IDeviceRepository deviceRepository)
    {
        _context = context;
        _deviceRepository = deviceRepository;
    }


    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var devices = await _deviceRepository.GetAllAsync();

        return Ok(devices);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetByID([FromRoute] int id)
    {
        var device = await _deviceRepository.GetByIdAsync(id);
        if (device is null)
        {
            return NotFound();
        }

        return Ok(device);
    }

    [HttpGet("by-name")]
    public async Task<IActionResult> GetByName([FromQuery] DeviceNameDto deviceName)
    {
        var device = await _deviceRepository.GetByNameAsync(deviceName);

        if (device is null)
            return NotFound();

        return Ok(device);

    }

    [HttpPost]

    public async Task<IActionResult> CreateDeviceAsync([FromBody] CreateDeviceRequestDto deviceDto)
    {
        var device = await _deviceRepository.CreateDeviceAsync(deviceDto);
        _context.Add(device);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPatch("update")]
    public async Task<IActionResult> UpdateDevice([FromBody] UpdateDeviceDto deviceRequest, [FromQuery] int id)
    {
        var device = await _deviceRepository.GetByIdAsync(id);

        if (device is null)
            return NotFound();

        _deviceRepository.UpdateDevice(device, deviceRequest);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> DeleteDevice([FromQuery] int id)
    {
        var device = await _deviceRepository.GetByIdAsync(id);

        if (device is null)
            return NotFound();

        _context.Device.Remove(device);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
