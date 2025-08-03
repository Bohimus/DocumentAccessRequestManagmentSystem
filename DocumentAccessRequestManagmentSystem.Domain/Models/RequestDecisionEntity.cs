namespace DocumentAccessRequestManagmentSystem.Domain.Models;

public record RequestDecisionEntity
{
    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = default!;
    public Guid DocumentId { get; set; }
    public DocumentEntity Document { get; set; } = default!;
    public AccessRequestEntity AccessRequest { get; set; } = default!;
    public Guid ReviewerUserId { get; set; }
    public UserEntity ReviewerUser { get; set; } = default!;
    public bool IsPositive { get; set; }
    public string Comment { get; set; } = default!;
}
