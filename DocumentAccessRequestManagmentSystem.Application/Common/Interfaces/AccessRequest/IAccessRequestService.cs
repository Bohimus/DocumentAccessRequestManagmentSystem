using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.AccessRequest;

namespace DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.AccessRequest;

public interface IAccessRequestService
{
    Task<IEnumerable<ReadAccessRequestDTO>> GetAccessRequests();
    Task<ReadAccessRequestDTO?> GetAccessRequest(GetAccessRequestDTO item);
    Task<ReadAccessRequestDTO?> CreateAccessRequest(CreateAccessRequestDTO item);
}