using DocumentVaultAPI.Domain.Interfaces;
using DocumentVaultAPI.Domain.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;

namespace DocumentVaultAPI.Data.Services
{
    public class FolderRepository : IFolderRepository
    {
        private readonly DbHelper _dbHelper;

        public FolderRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public List<Folder> GetAllFolders()
        {
            var folders = new List<Folder>();

            using (var conn = _dbHelper.GetConnection())
            {
                conn.Open();
                using var cmd = new SqlCommand("SELECT Id, FolderName, ParentFolderId FROM Folders", conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    folders.Add(new Folder
                    {
                        FolderId = (int)reader["Id"],
                        Name = reader["FolderName"].ToString(),
                        ParentFolderId = reader["ParentFolderId"] as int?
                    });
                }
            }

            return folders;
        }

        public void AddFolder(Folder folder)
        {
            using (var conn = _dbHelper.GetConnection())
            {
                conn.Open();
                using var cmd = new SqlCommand("INSERT INTO Folders (FolderName, ParentFolderId) VALUES (@Name, @ParentId)", conn);
                cmd.Parameters.AddWithValue("@Name", folder.Name);
                cmd.Parameters.AddWithValue("@ParentId", (object?)folder.ParentFolderId ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public async Task<List<FoldersPermission>> GetUserAcessDetails(int userId)
        {

            var folderAccess = new List<FoldersPermission>();

            using (var conn = _dbHelper.GetConnection())
            {
                await conn.OpenAsync();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "GetUserAccessDetails"; 
                    cmd.CommandType = CommandType.StoredProcedure;

                    var param = cmd.CreateParameter();
                    param.ParameterName = "@userId";
                    param.Value = userId;
                    cmd.Parameters.Add(param);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                                                

                            folderAccess.Add(new FoldersPermission
                            {
                                FolderId = (int)reader["FolderId"],
                                FolderName = reader["Name"].ToString(),
                                ParentFolderId = (int)reader["ParentFolderId"],
                                ParentFolderName = reader["ParentFolderName"].ToString(),
                            });
                        }
                    }
                }
            }

            // 5. Build LoginResponse
            return folderAccess;
            
        }


    }
}

