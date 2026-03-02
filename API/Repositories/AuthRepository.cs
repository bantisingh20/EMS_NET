using API.DTOs;
using API.Helpers;
using API.Interfaces;
using API.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace API.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly string _connectionString; 
        private readonly IConfiguration _config;
        private readonly JwtService _jwt;
        private readonly DapperContext _context;


        public AuthRepository(IConfiguration configuration, JwtService jwtService, DapperContext context)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
            _jwt = jwtService;
            _context = context;
        }


        public async Task<string?> LoginAsync(LoginRequestDto request)
        {
            try
            {
                using var conn = _context.CreateConnection();

                var query = @"
            SELECT 
                U.EmployeeId, U.Username, U.PasswordHash,
                E.FirstName, E.LastName, E.Email, E.Phone, E.Department, U.Role
            FROM Users AS U
            LEFT JOIN Employees AS E ON E.Id = U.EmployeeId
            WHERE U.Username = @Username AND E.IsActive = 1";

                // Query returns dynamic object
                var user = await conn.QueryFirstOrDefaultAsync(query, new { Username = request.Username });

                if (user == null)
                    return null; // Invalid username

                // Check password
                var hash = _jwt.HashPassword(request.Password);
                if (user.PasswordHash != hash)
                    return null; // Invalid password

                // Generate JWT with all user fields
                var token = _jwt.GenerateToken(user);

                string to = token;

                if (string.IsNullOrEmpty(token))
                    throw new Exception("Failed to generate token"); // extra safety

                return token;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"LoginAsync error: {ex.Message}");
                throw; // Let controller return 500
            }
        }
    }
}
