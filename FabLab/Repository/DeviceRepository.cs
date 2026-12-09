using Api.Data;
using Api.DTOs.DeviceDTOs;
using Api.Interfaces;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Repository;

public class DeviceRepository : IDeviceRepository
{
    private readonly AppDBContext _context;

    public DeviceRepository(AppDBContext context)
    {
        _context = context;
    }
    public async Task<Device> CreateDeviceAsync(CreateDeviceRequestDto deviceDto)
    {
        return new Device() { Name = deviceDto.Name.ToLower() };
    }

    public async Task<List<Device>> GetAllAsync()
    {
        return await _context.Device.ToListAsync();
    }

    public async Task<Device?> GetByIdAsync(int id)
    {
        return await _context.Device.FindAsync(id);
    }

    public async Task<Device?> GetByNameAsync(DeviceNameDto device)
    {
        return await _context.Device
        .FirstOrDefaultAsync(d => d.Name == device.Name.ToLower());
    }

    public void UpdateDevice(Device device, UpdateDeviceDto request)
    {
        device.Name = request.Name?.ToLower() ?? device.Name;
    }
}
