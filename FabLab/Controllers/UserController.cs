using Api.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/user")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly AppDBContext context;
    public UserController(AppDBContext context)
    {
        this.context = context;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var users = context.User.Take(1000).ToList();

        return Ok(users);
    }

    [HttpGet("{id}")]
    public IActionResult GetByID([FromRoute] int id)
    {
        var user = context.User.Find(id);
        if (user is null)
        {
            return NotFound();
        }

        return Ok(user);
    }
}
