using Microsoft.AspNetCore.Mvc;
using Api.Models;
using Api.DTOs.UserDTOs;
namespace Api.Interfaces;

public interface IUserRepository
{
    User CreateUser(CreateUserRequestDto userDto);
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByNameAsync(UserNameDto user);
   
    void UpdateUser(User user, UpdateUserDto request);
}
