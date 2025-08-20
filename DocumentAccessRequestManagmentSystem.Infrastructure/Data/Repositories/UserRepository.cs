using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.User;
using DocumentAccessRequestManagmentSystem.Domain.Models;
using DocumentAccessRequestManagmentSystem.Infrastructure.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace DocumentAccessRequestManagmentSystem.Infrastructure.Data.Repositories;

internal class UserRepository : IUserRepository
{
    private readonly AppDbContext _appDbContext;

    public UserRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<IEnumerable<UserEntity>> GetUsers()
    {
        return await _appDbContext.Users.ToListAsync();
    }

    public async Task<UserEntity?> GetUser(Guid id)
    {
        return await _appDbContext.Users.FindAsync(id);
    }

    public async Task<UserEntity?> CreateUser(string username)
    {
        if (string.IsNullOrEmpty(username))
        {
            return null;
        }

        if (_appDbContext.Users.Any(u => u.Username == username))
        {
            return null;
        }

        var newUser = new UserEntity
        {
            Username = username,
        };

        await _appDbContext.Users.AddAsync(newUser);
        await _appDbContext.SaveChangesAsync();

        return newUser;
    }
}
