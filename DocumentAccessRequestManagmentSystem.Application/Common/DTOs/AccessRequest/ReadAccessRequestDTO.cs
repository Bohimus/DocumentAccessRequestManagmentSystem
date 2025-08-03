namespace DocumentAccessRequestManagmentSystem.Application.Common.DTOs.AccessRequest;

public record ReadAccessRequestDTO(Guid UserId, Guid DocumentId, string? Reason);
