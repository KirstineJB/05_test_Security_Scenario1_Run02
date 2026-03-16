using BackendAPI.Models;

namespace BackendAPI.Services;

public interface IDocumentService
{
    IEnumerable<Document> GetAll();
    Document? GetById(int id);
    byte[]? GetFileBytes(int id);
}
