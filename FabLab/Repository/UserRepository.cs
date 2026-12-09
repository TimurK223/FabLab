using Api.Data;
using Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Security.Cryptography;
using Api.DTOs.UserDTOs;

namespace Api.Repository;

public class UserRepository : IUserRepository
{
    private readonly AppDBContext _context;

    public UserRepository(AppDBContext context)
    {
        _context = context;
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _context.User.ToListAsync();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.User.FindAsync(id);
    }

    public async Task<User?> GetByNameAsync(UserNameDto userName)
    {
        return await _context.User
        .FirstOrDefaultAsync(u =>
            u.Name == userName.Name.ToLower() &&
            u.SecondName == userName.SecondName.ToLower() &&
            u.Surname == userName.Surname.ToLower());
    }

    public async Task<User> CreateUserAsync(CreateUserRequestDto userDto)
    {
        var code = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
        var find = _context.User.FirstOrDefault(u => u.Code == code);
        while (find is not null)
        {
            code = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
            find = _context.User.FirstOrDefault(u => u.Code == code); 
        }

        return new User()
        {
            Code = code,
            Name = userDto.Name.ToLower(),
            SecondName = userDto.SecondName.ToLower(),
            Surname = userDto.Surname.ToLower(),
            Email = userDto.Email,
        };
    }

    public void UpdateUser(User user, UpdateUserDto request)
    {
        user.Code = request.Code ?? user.Code;
        user.Name = request.Name?.ToLower() ?? user.Name;
        user.SecondName = request.SecondName?.ToLower() ?? user.SecondName;
        user.Surname = request.Surname?.ToLower() ?? user.Surname;
        user.Email = request.Email?.ToLower() ?? user.Email;
        user.Permissions = request.Permissions ?? user.Permissions;
    }
}
