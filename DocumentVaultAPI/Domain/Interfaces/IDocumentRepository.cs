using DocumentVaultAPI.Domain.Models;

namespace DocumentVaultAPI.Domain.Interfaces
{
    public interface IDocumentRepository
    {
        List<Document> GetDocumentsByFolder(int folderId);
        Document? GetDocument(int docId);
        List<DocumentResponseDTO> GetDocumentVersions(int docId);
        void AddDocument(Document doc, string filePath, int uploadedBy);
         void AddDocumentVersion(int docId, string filePath, int uploadedBy);
        Document GetLatestDocument(int docId);
    }
}
