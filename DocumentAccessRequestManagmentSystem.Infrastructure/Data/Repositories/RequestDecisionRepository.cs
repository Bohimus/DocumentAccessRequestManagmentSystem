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
}
