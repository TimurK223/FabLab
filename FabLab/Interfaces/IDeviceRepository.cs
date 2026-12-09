using Api.DTOs.DeviceDTOs;
using Api.Models;

namespace Api.Interfaces;

public interface IDeviceRepository
{
    Device CreateDevice(CreateDeviceRequestDto deviceDto);
    Task<List<Device>> GetAllAsync();
    Task<Device?> GetByIdAsync(int id);
    Task<Device?> GetByNameAsync(DeviceNameDto device);
    void UpdateDevice(Device device, UpdateDeviceDto request);
}
