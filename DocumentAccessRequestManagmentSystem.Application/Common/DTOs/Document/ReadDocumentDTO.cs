namespace DocumentAccessRequestManagmentSystem.Application.Common.DTOs.Document;

public record ReadDocumentDTO(Guid Id, string Title, IEnumerable<Guid> Users);
