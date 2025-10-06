namespace DocumentVaultAPI.Domain.Models
{
    public class UploadDocumentDto
    {
        public int FolderId { get; set; }
        public int UserId { get; set; }
        public IFormFile File { get; set; }
    }
    public class UploadVersionDto
    {
        public int UserId { get; set; }
        public IFormFile File { get; set; }
    }

}
