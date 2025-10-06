using DocumentVaultAPI.Domain.Models;

namespace DocumentVaultAPI.Business.Interfaces
{
    public interface IFolderService
    {
        List<Folder> GetFoldersForUser(int userId);
        void CreateFolder(Folder folder);
         Task<List<FoldersPermission>> GetUserAcessDetails(int userId);
    }
}
