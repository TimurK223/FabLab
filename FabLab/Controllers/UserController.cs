using Api.Data;
using Api.DTOs;
using Api.Interfaces;
using Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/user")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly AppDBContext _context;
    private readonly IUserRepository _userRepository;
    public UserController(AppDBContext context, IUserRepository userRepository)
    {
        _context = context;
        _userRepository = userRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userRepository.GetAllAsync();

        return Ok(users.Select(u => u.UserToDto()));
    }

    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetByID([FromRoute] int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        return Ok(user.UserToDto());
    }

    [HttpPost]

    public IActionResult CreateUser([FromBody] CreateUserRequestDto userDto)
    {
        var user = _userRepository.CreateUser(userDto);
        _context.Add(user);
        _context.SaveChanges();
        return Ok(user);
    }

    [HttpPut]
    
    public IActionResult UpdateUserByName([FromBody] )
    {

    }
}
