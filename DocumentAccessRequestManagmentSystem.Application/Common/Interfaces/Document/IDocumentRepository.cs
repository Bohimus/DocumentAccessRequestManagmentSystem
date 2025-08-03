using DocumentAccessRequestManagmentSystem.Domain.Models;

namespace DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.Document;

public interface IDocumentRepository
{
    Task<IEnumerable<DocumentEntity>> GetDocuments();
}
