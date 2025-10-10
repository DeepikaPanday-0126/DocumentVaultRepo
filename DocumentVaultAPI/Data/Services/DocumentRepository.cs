using DocumentVaultAPI.Domain.Interfaces;
using DocumentVaultAPI.Domain.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DocumentVaultAPI.Data.Services
{
    public class DocumentRepository: IDocumentRepository
        {
            private readonly DbHelper _dbHelper;

            public DocumentRepository(DbHelper dbHelper)
            {
                _dbHelper = dbHelper;
            }

            public List<Document> GetDocumentsByFolder(int folderId)
            {
                var docs = new List<Document>();

                using var conn = _dbHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("SELECT Id, FolderId, DocumentName, CreatedAt FROM Documents WHERE FolderId=@FolderId", conn);
                cmd.Parameters.AddWithValue("@FolderId", folderId);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    docs.Add(new Document
                    {
                        DocumentId = (int)reader["Id"],
                        FolderId = (int)reader["FolderId"],
                        FileName = reader["DocumentName"].ToString(),
                        CreatedAt = (DateTime)reader["CreatedAt"],
                    });
                }

                return docs;
            }

            public Document? GetDocument(int docId)
            {
                using var conn = _dbHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("SELECT Id, FolderId,  DocumentName, CreatedAt FROM Documents WHERE DocumentId=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", docId);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Document
                    {
                        DocumentId = (int)reader["Id"],
                        FolderId = (int)reader["FolderId"],
                        FileName = reader["Name"].ToString(),
                        CreatedAt = (DateTime)reader["CreatedAt"]
                    };
                }

                return null;
            }

            public List<DocumentResponseDTO> GetDocumentVersions(int docId)
            {
                var versions = new List<DocumentResponseDTO>();

                using var conn = _dbHelper.GetConnection();
                conn.Open();
            using var cmd = new SqlCommand(" SELECT   dv.Id AS VersionId,  dv.DocumentId,  dv.VersionNumber,  dv.FilePath,  dv.UploadedAt  ,d.DocumentName FROM DocumentVersions dv JOIN Documents d ON dv.DocumentId = d.Id WHERE dv.DocumentId = @Id ORDER BY dv.VersionNumber DESC", conn);
            cmd.Parameters.AddWithValue("@Id", docId);
            using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    versions.Add(new DocumentResponseDTO
                    {
                        VersionId = (int)reader["VersionId"],
                        DocumentId = (int)reader["DocumentId"],
                        VersionNumber = (int)reader["VersionNumber"],
                        FilePath = reader["FilePath"].ToString(),
                        UploadedAt = (DateTime)reader["UploadedAt"],
                        DocumentName = reader["DocumentName"].ToString(),
                    });
                }

                return versions;

          
            
        }

        public void AddDocument(Document doc, string filePath, int uploadedBy)
        {
            using var conn = _dbHelper.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand("InsertDocumentWithVersion", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FolderId", doc.FolderId);
            cmd.Parameters.AddWithValue("@DocumentName", doc.FileName);
            cmd.Parameters.AddWithValue("@UploadedBy", uploadedBy); 
            cmd.Parameters.AddWithValue("@FilePath", filePath);

            cmd.ExecuteNonQuery();
        }
        public void AddDocumentVersion(int docId, string filePath, int uploadedBy)
        {
            using var conn = _dbHelper.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand("AddDocumentVersion", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@DocumentId", docId);
            cmd.Parameters.AddWithValue("@UploadedBy", uploadedBy);
            cmd.Parameters.AddWithValue("@FilePath", filePath);

            cmd.ExecuteNonQuery(); 
        }



        public Document GetLatestDocument(int docId)
        {
            string query = @"SELECT TOP 1
                d.DocumentName,
                dv.Id AS VersionId,
                d.FolderId,
                dv.VersionNumber,
                dv.FilePath,
                dv.UploadedBy,
                dv.UploadedAt
            FROM DocumentVersions dv
            JOIN Documents d ON dv.DocumentId = d.Id
            WHERE dv.DocumentId = @docId
            ORDER BY dv.VersionNumber DESC;";  

            var parameters = new[]
            {
                new SqlParameter("@DocId", docId)
             };

            var dt = _dbHelper.ExecuteQuery(query, parameters);
            if (dt.Rows.Count == 0) return null;

            return new Document
            {
                FolderId = Convert.ToInt32(dt.Rows[0]["FolderId"]),
                FileName = dt.Rows[0]["DocumentName"].ToString(),
                CreatedBy = dt.Rows[0]["UploadedBy"].ToString()
            };
        }

    }
}

