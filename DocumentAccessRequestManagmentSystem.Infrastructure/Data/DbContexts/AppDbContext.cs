using DocumentAccessRequestManagmentSystem.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DocumentAccessRequestManagmentSystem.Infrastructure.Data.DbContexts;

internal class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
        SeedUsers();
    }

    private void SeedUsers()
    {
        Users.AddRange
        (
            [
                new(Guid.NewGuid(), "John"),
                new(Guid.NewGuid(), "Sarah")
            ]
        );

        SaveChanges();
    }
}
