namespace DocumentAccessRequestManagmentSystem.Application.Common.DTOs.AccessRequest;

public record CreateAccessRequestDTO(Guid UserId, Guid DocumentId, string? Reason);
