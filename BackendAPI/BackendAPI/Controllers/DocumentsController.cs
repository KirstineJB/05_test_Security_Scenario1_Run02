using BackendAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BackendAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;

    public DocumentsController(IDocumentService documentService)
    {
        _documentService = documentService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var documents = _documentService.GetAll();
        return Ok(documents);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var document = _documentService.GetById(id);
        if (document is null)
            return NotFound();

        return Ok(document);
    }

    [HttpGet("{id:int}/download")]
    public IActionResult Download(int id)
    {
        var document = _documentService.GetById(id);
        if (document is null)
            return NotFound();

        var fileBytes = _documentService.GetFileBytes(id);
        if (fileBytes is null)
            return NotFound("File content not found.");

        return File(fileBytes, document.ContentType, document.FileName);
    }
}
