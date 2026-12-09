using Api.Data;
using Api.DTOs;
using Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Security.Cryptography;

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

    public User CreateUser(CreateUserRequestDto userDto)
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
            Name = userDto.Name,
            SecondName = userDto.SecondName,
            Surname = userDto.Surname,
            Email = userDto.Email,
        };
    }
}
