using DocumentAccessRequestManagmentSystem.Domain.Models;

namespace DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.RequestDecision;

public interface IRequestDecisionRepository
{
    Task<IEnumerable<RequestDecisionEntity>> GetRequestDecisions();
}