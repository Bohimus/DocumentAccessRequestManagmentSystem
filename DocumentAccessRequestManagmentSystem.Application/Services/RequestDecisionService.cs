using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.AccessRequest;
using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.RequestDecision;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.AccessRequest;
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

    public async Task<ReadRequestDecisionDTO?> GetRequestDecision(GetRequestDecisionDTO item)
    {
        var decisionRequest = await _requestDecisionRepository.GetRequestDecision(item.UserId, item.DocumentId);
        return decisionRequest is null ? null : new ReadRequestDecisionDTO(decisionRequest.UserId, decisionRequest.DocumentId, decisionRequest.ReviewerUserId, decisionRequest.IsPositive, decisionRequest.Comment);
    }

    public async Task<ReadRequestDecisionDTO?> CreateRequestDecision(CreateRequestDecisionDTO item)
    {
        var decisionRequest = await _requestDecisionRepository.CreateRequestDecision(item.UserId, item.DocumentId, item.ReviewerUserId, item.IsPositive, item.Comment);
        return decisionRequest is null ? null : new ReadRequestDecisionDTO(decisionRequest.UserId, decisionRequest.DocumentId, decisionRequest.ReviewerUserId, decisionRequest.IsPositive, decisionRequest.Comment);
    }
}