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
        var userId = new Guid("11111111-1111-1111-1111-111111111111");
        var user = new UserEntity { Id = userId, Username = "User" };
        Users.Add(user);

        Documents.RemoveRange(Documents);
        var documentId = new Guid("22222222-2222-2222-2222-222222222222");
        var document = new DocumentEntity { Id = documentId, Title = "Document" };
        document.AccessibleUsers.Add(user);
        Documents.Add(document);

        //AccessRequests.RemoveRange(AccessRequests);
        //var accessRequest = new AccessRequestEntity { UserId = userId, DocumentId = documentId, Reason = "Reason" };
        //AccessRequests.Add(accessRequest);

        SaveChanges();
    }
}
