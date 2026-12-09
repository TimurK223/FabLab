using Api.Data;
using Api.DTOs.UserDTOs;
using Api.Interfaces;
using Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Formats.Asn1;

namespace Api.Controllers;

[Route("api/users")]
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

        return Ok(users);
        //return Ok(users.Select(u => u.UserToDto()));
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

    [HttpGet]
    [Route("{Name}/{SecondName}/{Surname}")]
    public async Task<IActionResult> GetByName([FromRoute] UserNameDto userName)
    {
        var user = await _userRepository.GetByNameAsync(userName);

        if (user is null)
            return NotFound();

        return Ok(user.UserToDto());

    }

    [HttpPost]

    public async Task<IActionResult> CreateUserAsync([FromBody] CreateUserRequestDto userDto)
    {
        var user = await _userRepository.CreateUserAsync(userDto);
        _context.Add(user);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPatch]
    [Route("{id}")]
    
    public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto userRequest, [FromRoute] int id )
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
            return NotFound();

        _userRepository.UpdateUser(user, userRequest);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete]
    [Route("{id}")]

    public async Task<IActionResult> DeleteUser([FromRoute] int id) 
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
            return NotFound();

        _context.User.Remove(user);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
