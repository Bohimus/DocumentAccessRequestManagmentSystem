namespace DocumentAccessRequestManagmentSystem.Domain.Models;

public record AccessRequestEntity
{
    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = default!;

    public Guid DocumentId { get; set; }
    public DocumentEntity Document { get; set; } = default!;

    public string? Reason { get; init; }

    public RequestDecisionEntity? RequestDecision { get; init; }
}
