namespace DocumentAccessRequestManagmentSystem.Domain.Models;

public record UserEntity
{
    public Guid Id { get; set; }
    public string Username { get; set; } = default!;
    public ICollection<DocumentEntity> AccessibleDocuments { get; init; } = [];
}
