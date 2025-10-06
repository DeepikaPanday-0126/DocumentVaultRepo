using DocumentVaultAPI.Business.Interfaces;
using DocumentVaultAPI.Business.Services;
using DocumentVaultAPI.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DocumentVaultAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        private readonly IFolderService _folderService;

        public LoginController(IConfiguration configuration, IFolderService folderService)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
            _folderService = folderService;
        }

        [HttpPost("authenticate")]
        public async Task<IActionResult> Authenticate([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("Username and password are required.");

            User user = await GetUserAsync(request.Username);

            if (user == null)
                return Unauthorized("Invalid username or password.");

         
            bool validPassword = request.Password == user.PasswordHash;
            if (!validPassword)
                return Unauthorized("Invalid username or password.");

          
            string token = GenerateJwtToken(user);

            var folderAccess = await _folderService.GetUserAcessDetails(user.Id);

            var response = new LoginResponse
            {
                Token = token,
                DisplayName = user.DisplayName,
                Groups = user.Groups,
                FolderAccess = folderAccess
            };

            return Ok(response);
        }

      
        private async Task<User> GetUserAsync(string username)
        {
            User user = null;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = @"
                    SELECT U.Id, U.Username, U.PasswordHash, U.DisplayName
                    FROM Users U                
                    WHERE U.Username = @Username";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            if (user == null)
                            {
                                user = new User
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                    Username = reader.GetString(reader.GetOrdinal("Username")),
                                    PasswordHash = reader["PasswordHash"] as string,
                                    DisplayName = reader["DisplayName"] as string
                                };
                            }                        
                        }
                    }
                }
            }
            return user;
        }

        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim("displayName", user.DisplayName ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var group in user.Groups)
                claims.Add(new Claim("groups", group));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
