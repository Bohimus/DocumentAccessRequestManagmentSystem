using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.RequestDecision;
using DocumentAccessRequestManagmentSystem.Domain.Models;
using DocumentAccessRequestManagmentSystem.Infrastructure.Data.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace DocumentAccessRequestManagmentSystem.Infrastructure.Data.Repositories;

internal class RequestDecisionRepository : IRequestDecisionRepository
{
    private readonly AppDbContext _appDbContext;

    public RequestDecisionRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<IEnumerable<RequestDecisionEntity>> GetRequestDecisions()
    {
        return await _appDbContext.RequestDecisions.ToListAsync();
    }

    public async Task<RequestDecisionEntity?> GetRequestDecision(Guid userId, Guid documentId)
    {
        return await _appDbContext.RequestDecisions.FindAsync(userId, documentId);
    }

    public async Task<RequestDecisionEntity?> CreateRequestDecision(Guid userId, Guid documentId, Guid reviewerUserId, bool isPositive, string? comment)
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

        var reviewerUser = await _appDbContext.Users.FindAsync(reviewerUserId);

        if (reviewerUser is null)
        {
            return null;
        }

        var accessRequest = await _appDbContext.AccessRequests.FindAsync(userId, documentId);

        if (accessRequest is null)
        {
            return null;
        }

        if (document.AccessibleUsers.Any(au => au.Id == userId))
        {
            return null;
        }

        if(!document.AccessibleUsers.Any(au => au.Id == reviewerUserId))
        {
            return null;
        }

        if (reviewerUser is null)
        {
            return null;
        }

        var requestDecision = await _appDbContext.RequestDecisions.FindAsync(userId, documentId);

        if (requestDecision is not null)
        {
            return null;
        }

        var newRequestDecision = new RequestDecisionEntity
        {
            UserId = userId,
            DocumentId = documentId,
            ReviewerUserId = reviewerUserId,
            IsPositive = isPositive,
            Comment = comment
        };

        document.AccessibleUsers.Add(user);

        _appDbContext.Documents.Update(document);
        await _appDbContext.RequestDecisions.AddAsync(newRequestDecision);
        await _appDbContext.SaveChangesAsync();

        return newRequestDecision;
    }
}
