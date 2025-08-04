using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.AccessRequest;
using DocumentAccessRequestManagmentSystem.Domain.Models;
using DocumentAccessRequestManagmentSystem.Infrastructure.Data.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace DocumentAccessRequestManagmentSystem.Infrastructure.Data.Repositories;

internal class AccessRequestRepository : IAccessRequestRepository
{
    private readonly AppDbContext _appDbContext;

    public AccessRequestRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<IEnumerable<AccessRequestEntity>> GetAccessRequests()
    {
        return await _appDbContext.AccessRequests.ToListAsync();
    }

    public async Task<AccessRequestEntity?> GetAccessRequest(Guid userId, Guid documentId)
    {
        return await _appDbContext.AccessRequests.FindAsync(userId, documentId);
    }

    public async Task<AccessRequestEntity?> CreateAccessRequest(Guid userId, Guid documentId, string? reason)
    {
        var user = await _appDbContext.Users.FindAsync(userId);

        if (user is null)
        {
            return null;
        }

        var document = await _appDbContext.Documents.FindAsync(documentId);

        if (document is null)
        {
            return null;
        }

        if (document.AccessibleUsers.Any(au => au.Id == userId))
        {
            return null;
        }

        var accessRequest = await _appDbContext.AccessRequests.FindAsync(userId, documentId);

        if (accessRequest is not null)
        {
            return null;
        }

        var newAccessRequest = new AccessRequestEntity
        {
            UserId = userId,
            DocumentId = documentId,
            Reason = reason
        };

        await _appDbContext.AccessRequests.AddAsync(newAccessRequest);
        await _appDbContext.SaveChangesAsync(); 

        return newAccessRequest;
    }
}
