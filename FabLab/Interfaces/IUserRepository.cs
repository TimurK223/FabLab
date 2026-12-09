using Microsoft.AspNetCore.Mvc;
using Api.Models;
using Api.DTOs.UserDTOs;
namespace Api.Interfaces;

public interface IUserRepository
{
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByNameAsync(UserNameDto user);
    Task<User> CreateUserAsync(CreateUserRequestDto userDto);

    void UpdateUser(User user, UpdateUserDto request);
}
