using DocumentVaultAPI.Business.Interfaces;
using DocumentVaultAPI.Domain.Interfaces;
using DocumentVaultAPI.Domain.Models;

namespace DocumentVaultAPI.Business.Services
{
    public class FolderService : IFolderService
    {
        private readonly IFolderRepository _repo;

        public FolderService(IFolderRepository repo)
        {
            _repo = repo;
        }

        public List<Folder> GetFoldersForUser(int userId)
        {
            
            return _repo.GetAllFolders();
        }

        public void CreateFolder(Folder folder)
        {
            _repo.AddFolder(folder);
        }

        public async Task<List<FoldersPermission>> GetUserAcessDetails(int userId)
        {
            return await _repo.GetUserAcessDetails(userId);
        }
    }
}
