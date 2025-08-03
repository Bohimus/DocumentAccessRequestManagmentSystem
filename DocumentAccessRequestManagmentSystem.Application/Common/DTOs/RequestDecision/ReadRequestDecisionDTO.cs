namespace DocumentAccessRequestManagmentSystem.Application.Common.DTOs.RequestDecision;

public record ReadRequestDecisionDTO(Guid UserId, Guid DocumentId, Guid ReviewerUserId, bool IsPositive, string Comment);
