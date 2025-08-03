using DocumentAccessRequestManagmentSystem.Application.Common.Interfaces.Document;
using Microsoft.AspNetCore.Mvc;

namespace DocumentAccessRequestManagmentSystem.API.Controllers;

[ApiController]
[Route("[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;

    public DocumentsController(IDocumentService documentService)
    {
        _documentService = documentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetDocuments()
    {
        var documents = await _documentService.GetDocuments();
        return Ok(documents);
    }
}
