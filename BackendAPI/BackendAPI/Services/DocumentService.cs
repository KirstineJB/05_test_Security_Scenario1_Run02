using BackendAPI.Models;

namespace BackendAPI.Services;

public class DocumentService : IDocumentService
{
    private readonly List<Document> _documents;
    private readonly string _documentsFolder;

    public DocumentService(IWebHostEnvironment env)
    {
        _documentsFolder = Path.Combine(env.ContentRootPath, "Documents");

        _documents = new List<Document>
        {
            new Document
            {
                Id = 1,
                Name = "Project Overview",
                Description = "High-level overview of the project scope and objectives.",
                ContentType = "text/plain",
                FileName = "project-overview.txt",
                UploadDate = new DateTime(2025, 11, 3),
                FileSize = GetFileSize("project-overview.txt")
            },
            new Document
            {
                Id = 2,
                Name = "Technical Specification",
                Description = "Detailed technical requirements and architecture decisions.",
                ContentType = "text/plain",
                FileName = "technical-specification.txt",
                UploadDate = new DateTime(2025, 12, 15),
                FileSize = GetFileSize("technical-specification.txt")
            },
            new Document
            {
                Id = 3,
                Name = "Release Notes",
                Description = "Changelog and release notes for the latest version.",
                ContentType = "text/plain",
                FileName = "release-notes.txt",
                UploadDate = new DateTime(2026, 1, 20),
                FileSize = GetFileSize("release-notes.txt")
            }
        };
    }

    public IEnumerable<Document> GetAll() => _documents;

    public Document? GetById(int id) =>
        _documents.FirstOrDefault(d => d.Id == id);

    public byte[]? GetFileBytes(int id)
    {
        var document = GetById(id);
        if (document is null) return null;

        var filePath = Path.Combine(_documentsFolder, document.FileName);
        if (!File.Exists(filePath)) return null;

        return File.ReadAllBytes(filePath);
    }

    private long GetFileSize(string fileName)
    {
        var filePath = Path.Combine(_documentsFolder, fileName);
        return File.Exists(filePath) ? new FileInfo(filePath).Length : 0;
    }
}
