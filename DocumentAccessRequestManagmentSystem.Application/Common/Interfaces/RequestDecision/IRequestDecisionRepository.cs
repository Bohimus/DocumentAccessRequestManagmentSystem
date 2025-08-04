using DocumentAccessRequestManagmentSystem.Domain.Models;

namespace DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.RequestDecision;

public interface IRequestDecisionRepository
{
    Task<IEnumerable<RequestDecisionEntity>> GetRequestDecisions();
    Task<RequestDecisionEntity?> GetRequestDecision(Guid userId, Guid documentId);
    Task<RequestDecisionEntity?> CreateRequestDecision(Guid userId, Guid documentId, Guid reviewerUserId, bool isPositive, string? comment);
}