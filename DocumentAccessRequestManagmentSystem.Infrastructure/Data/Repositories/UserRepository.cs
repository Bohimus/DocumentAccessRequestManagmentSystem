using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.User;
using DocumentAccessRequestManagmentSystem.Domain.Models;
using DocumentAccessRequestManagmentSystem.Infrastructure.Data.DbContexts;
using Microsoft.EntityFrameworkCore;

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
}
