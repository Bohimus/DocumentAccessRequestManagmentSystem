using DocumentAccessRequestManagmentSystem.Application.Common.DTOs.Document;
using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.Document;

namespace DocumentAccessRequestManagmentSystem.Application.Services;

internal class DocumentService : IDocumentService
{
    private readonly IDocumentRepository _documentRepository;

    public DocumentService(IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
    }

    public async Task<IEnumerable<ReadDocumentDTO>> GetDocuments()
    {
        var documents = await _documentRepository.GetDocuments();
        return documents.Select(d => new ReadDocumentDTO(d.Id, d.Title, d.AccessibleUsers.Select(u => u.Id)));
    }
}