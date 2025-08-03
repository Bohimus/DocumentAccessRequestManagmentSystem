using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.RequestDecision;

namespace DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.RequestDecision;

public interface IRequestDecisionService
{
    Task<IEnumerable<ReadRequestDecisionDTO>> GetRequestDecisions();
}
