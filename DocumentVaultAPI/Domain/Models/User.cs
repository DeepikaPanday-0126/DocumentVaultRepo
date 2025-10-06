namespace DocumentVaultAPI.Domain.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string DisplayName { get; set; }
        public List<string> Groups { get; set; } = new List<string>();
    }
}
