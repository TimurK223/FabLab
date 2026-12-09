using Microsoft.AspNetCore.Mvc;
using Api.Models;
using Api.DTOs;
namespace Api.Interfaces;

public interface IUserRepository
{
    Task<List<User>> GetAllAsync();
    Task<User> GetByIdAsync(int id);
    User CreateUser(CreateUserRequestDto userDto);
    //Task<IActionResult> GetByCode()
}
