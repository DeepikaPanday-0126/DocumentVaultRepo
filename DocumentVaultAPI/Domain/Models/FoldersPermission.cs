namespace DocumentVaultAPI.Domain.Models
{
    public class FoldersPermission
    {
        public int ParentFolderId { get; set; }
        public string ParentFolderName { get; set; }
        public int FolderId { get; set; }
        public string FolderName { get; set; }
    }
}
