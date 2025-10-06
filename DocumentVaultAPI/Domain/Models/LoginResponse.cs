namespace DocumentVaultAPI.Domain.Models
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public string DisplayName { get; set; }
        public List<string> Groups { get; set; }
        public List<FoldersPermission> FolderAccess { get; set; }
    }

}
