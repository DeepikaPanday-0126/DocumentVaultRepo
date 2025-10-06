using DocumentVaultAPI.Domain.Models;

namespace DocumentVaultAPI.Data.Interfaces
{
    public interface IFolderRepository
    {
        void AddFolder(Folder folder);
        List<Folder> GetAllFolders();
         Task<List<FoldersPermission>> GetUserAcessDetails(int userId);
    }
}
