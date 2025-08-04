using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.AccessRequest;
using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.RequestDecision;

namespace DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.RequestDecision;

public interface IRequestDecisionService
{
    Task<IEnumerable<ReadRequestDecisionDTO>> GetRequestDecisions();
    Task<ReadRequestDecisionDTO?> GetRequestDecision(GetRequestDecisionDTO item);
    Task<ReadRequestDecisionDTO?> CreateRequestDecision(CreateRequestDecisionDTO item);
}
