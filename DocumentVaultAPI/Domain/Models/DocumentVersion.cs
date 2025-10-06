namespace DocumentVaultAPI.Domain.Models
{
    public class DocumentVersion
    {
        public int VersionId { get; set; }
        public int DocumentId { get; set; }
        public int VersionNumber { get; set; }
        public string FilePath { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}
