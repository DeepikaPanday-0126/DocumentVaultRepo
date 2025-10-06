namespace DocumentVaultAPI.Domain.Models
{
    public class Folder
    {
        public int FolderId { get; set; }
        public string Name { get; set; }
        public int? ParentFolderId { get; set; }
    }
}
