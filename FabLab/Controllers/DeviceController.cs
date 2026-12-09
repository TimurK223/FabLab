using Api.Data;
using Api.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
public class DeviceController : ControllerBase
{
    private readonly AppDBContext _context;
    private readonly IUserRepository _userRepository;
    public DeviceController(AppDBContext context, IDeviceRepository userRepository)
    {
        _context = context;
        _userRepository = userRepository;
    }
}
