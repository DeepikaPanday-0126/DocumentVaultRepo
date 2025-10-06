using DocumentVaultAPI.Domain.Models;

namespace DocumentVaultAPI.Business.Interfaces
{
    public interface IDocumentService
    {
        List<Document> GetDocumentsByFolder(int folderId);
        Document? GetDocument(int docId);
        List<DocumentResponseDTO> GetVersions(int docId);
        void CreateDocument(Document doc, string filePath, int uploadedBy);
        void UploadNewVersion(int docId, string filePath, int uploadedBy);
        Document GetLatestDocument(int docId);
    }
}
