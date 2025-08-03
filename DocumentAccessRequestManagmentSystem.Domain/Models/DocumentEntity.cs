namespace DocumentAccessRequestManagmentSystem.Domain.Models;

public record DocumentEntity
{
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public ICollection<UserEntity> AccessibleUsers { get; init; } = [];
}
