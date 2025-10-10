using DocumentVaultAPI.Business.Interfaces;
using DocumentVaultAPI.Data;
using DocumentVaultAPI.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace DocumentVaultAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
  
    public class FoldersController : ControllerBase
    {
        private readonly IFolderService _folderService;

        public FoldersController(IFolderService folderService)
        {
            _folderService = folderService;
        }

        [HttpGet("{userId}")]
        public ActionResult<List<Folder>> GetFolders(int userId)
        {
            var folders = _folderService.GetFoldersForUser(userId);
            return Ok(folders);
        }

        [HttpPost]
        public IActionResult AddFolder(Folder folder)
        {
            _folderService.CreateFolder(folder);
            return Ok(new { message = "Folder created successfully" });
        }
    }
}
