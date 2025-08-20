using DocumentAccessRequestManagmentSystem.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DocumentAccessRequestManagmentSystem.Infrastructure.Data.DbContexts;

internal class AppDbContext : DbContext
{
    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<DocumentEntity> Documents => Set<DocumentEntity>();
    public DbSet<AccessRequestEntity> AccessRequests => Set<AccessRequestEntity>();
    public DbSet<RequestDecisionEntity> RequestDecisions => Set<RequestDecisionEntity>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
        SeedData();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .Entity<AccessRequestEntity>()
            .HasKey(ar => new { ar.UserId, ar.DocumentId });

        modelBuilder
            .Entity<RequestDecisionEntity>()
            .HasKey(rd => new { rd.UserId, rd.DocumentId });

        modelBuilder.Entity<AccessRequestEntity>()
            .HasOne(ar => ar.RequestDecision)
            .WithOne(rd => rd.AccessRequest)
            .HasForeignKey<RequestDecisionEntity>(rd => new { rd.UserId, rd.DocumentId });
    }

    private void SeedData()
    {
        Users.RemoveRange(Users);
        var userId1 = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1");
        var user1 = new UserEntity { Id = userId1, Username = "John" };
        Users.Add(user1);

        var userId2 = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2");
        var user2 = new UserEntity { Id = userId2, Username = "Sarah" };
        Users.Add(user2);

        Documents.RemoveRange(Documents);
        var documentId = new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd");
        var document = new DocumentEntity { Id = documentId, Title = "Constitution" };
        document.AccessibleUsers.Add(user1);
        Documents.Add(document);

        SaveChanges();
    }
}
