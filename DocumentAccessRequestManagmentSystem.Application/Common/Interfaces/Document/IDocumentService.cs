using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.Document;

namespace DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.Document;

public interface IDocumentService
{
    Task<IEnumerable<ReadDocumentDTO>> GetDocuments();
}