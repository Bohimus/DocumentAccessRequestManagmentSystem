using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.Document;
using DocumentAccessRequestManagmentSystem.Domain.Models;
using DocumentAccessRequestManagmentSystem.Infrastructure.Data.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace DocumentAccessRequestManagmentSystem.Infrastructure.Data.Repositories;

internal class DocumentRepository : IDocumentRepository
{
    private readonly AppDbContext _appDbContext;

    public DocumentRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<IEnumerable<DocumentEntity>> GetDocuments()
    {
        return await _appDbContext.Documents.ToListAsync();
    }

    public async Task<DocumentEntity> CreateDocument(string title)
    {
        var document = new DocumentEntity { Title = title };
        _appDbContext.Documents.Add(document);
        await _appDbContext.SaveChangesAsync();
        return document;
    }
}
