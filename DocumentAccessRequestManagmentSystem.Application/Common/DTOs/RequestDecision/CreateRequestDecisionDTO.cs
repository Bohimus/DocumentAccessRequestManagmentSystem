namespace DocumentAccessRequestManagmentSystem.Application.Common.DTOs.RequestDecision;

public record CreateRequestDecisionDTO(Guid UserId, Guid DocumentId, Guid ReviewerUserId, bool IsPositive, string? Comment);
