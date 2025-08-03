using DocumentAccessRequestManagmentSystem.Domain.Models;

namespace DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.AccessRequest;

public interface IAccessRequestRepository
{
    Task<IEnumerable<AccessRequestEntity>> GetAccessRequests();
    Task<AccessRequestEntity?> GetAccessRequest(Guid userId, Guid documentId);
    Task<AccessRequestEntity?> CreateAccessRequest(Guid userId, Guid documentId, string? reason);
}