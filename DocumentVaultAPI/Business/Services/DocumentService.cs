using DocumentVaultAPI.Business.Interfaces;
using DocumentVaultAPI.Domain.Interfaces;
using DocumentVaultAPI.Domain.Models;

namespace DocumentVaultAPI.Business.Services
{
    public class DocumentService : IDocumentService
        {
            private readonly IDocumentRepository _repo;

            public DocumentService(IDocumentRepository repo)
            {
                _repo = repo;
            }

            public List<Document> GetDocumentsByFolder(int folderId) => _repo.GetDocumentsByFolder(folderId);

            public Document? GetDocument(int docId) => _repo.GetDocument(docId);

            public List<DocumentResponseDTO> GetVersions(int docId) => _repo.GetDocumentVersions(docId);

            public void CreateDocument(Document doc, string filePath, int uploadedBy) => _repo.AddDocument(doc, filePath,  uploadedBy);

            public void UploadNewVersion(int docId, string filePath, int uploadedBy) => _repo.AddDocumentVersion(docId, filePath,uploadedBy);

            public  Document GetLatestDocument(int docId) => _repo.GetLatestDocument(docId);


    }
    }


