namespace DocumentVaultAPI.Domain.Models
{
    public class Document
    {
        public int DocumentId { get; set; }
        public int FolderId { get; set; }
        public string FileName { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        public string LatestPath { get; set; }
    }
}
