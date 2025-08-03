using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.AccessRequest;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.AccessRequest;

namespace DocumentAccessRequestManagmentSystem.Application.Services;

internal class AccessRequestService : IAccessRequestService
{
    private readonly IAccessRequestRepository _accessRequestRepository;

    public AccessRequestService(IAccessRequestRepository accessRequestRepository)
    {
        _accessRequestRepository = accessRequestRepository;
    }

    public async Task<IEnumerable<ReadAccessRequestDTO>> GetAccessRequests()
    {
        var accessRequests = await _accessRequestRepository.GetAccessRequests();
        return accessRequests.Select(aq => new ReadAccessRequestDTO(aq.UserId, aq.DocumentId, aq.Reason));
    }

    public async Task<ReadAccessRequestDTO?> GetAccessRequest(GetAccessRequestDTO item)
    {
        var accessRequest = await _accessRequestRepository.GetAccessRequest(item.UserId, item.DocumentId);
        return accessRequest is null ? null : new ReadAccessRequestDTO(accessRequest.UserId, accessRequest.DocumentId, accessRequest.Reason);
    }

    public async Task<ReadAccessRequestDTO?> CreateAccessRequest(CreateAccessRequestDTO item)
    {
        var accessRequest = await _accessRequestRepository.CreateAccessRequest(item.UserId, item.DocumentId, item.Reason);
        return accessRequest is null ? null : new ReadAccessRequestDTO(accessRequest.UserId, accessRequest.DocumentId, accessRequest.Reason);
    }
}
