using Api.DTOs.DeviceDTOs;
using Api.Models;

namespace Api.Interfaces;

public interface IDeviceRepository
{
    Task<List<Device>> GetAllAsync();
    Task<Device> GetByIdAsync(int id);
    Task<Device?> GetByNameAsync(DeviceNameDto user);
    Task<Device> CreateDeviceAsync(CreateDeviceRequestDto userDto);

    void UpdateDevice(Device user, UpdateDeviceDto request);
}
