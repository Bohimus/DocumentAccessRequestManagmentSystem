using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.RequestDecision;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.RequestDecision;

namespace DocumentAccessRequestManagmentSystem.Application.Services;

internal class RequestDecisionService : IRequestDecisionService
{
    private readonly IRequestDecisionRepository _requestDecisionRepository;

    public RequestDecisionService(IRequestDecisionRepository requestDecisionRepository)
    {
        _requestDecisionRepository = requestDecisionRepository;
    }

    public async Task<IEnumerable<ReadRequestDecisionDTO>> GetRequestDecisions()
    {
        var requestDecisions = await _requestDecisionRepository.GetRequestDecisions();
        return requestDecisions.Select(rd => new ReadRequestDecisionDTO(rd.UserId, rd.DocumentId, rd.ReviewerUserId, rd.IsPositive, rd.Comment));
    }
}