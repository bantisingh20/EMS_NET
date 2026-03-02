using API.Helpers;
using API.Interfaces;
using API.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace API.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;
        private readonly DapperContext _context;
        private readonly JwtService _jwtService;
        public EmployeeRepository(IConfiguration configuration, DapperContext context, JwtService jwtService)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
            _context = context;
            _jwtService = jwtService;
        }

        

        public async Task<object> GetAllAsync()
        {
            using var conn = _context.CreateConnection();
            try
            {
                var whereClause = "WHERE IsActive = 1";
                var parameters = new DynamicParameters();


                var totalCount = await conn.ExecuteScalarAsync<int>(
                    $"SELECT COUNT(*) FROM Employees {whereClause}", parameters);


                var employees = await conn.QueryAsync<Employee>(
                    $@"SELECT Id, FirstName, LastName, Email, Phone, Department, Position, HireDate, IsActive,CreatedAt,UpdatedAt FROM Employees {whereClause} ");

                long startSrNo = 1;
                var result = employees.Select((emp, index) => new
                {

                    emp.Id,
                    emp.FirstName,
                    emp.LastName,
                    emp.Email,
                    emp.Phone,
                    emp.Department,
                    emp.Position,
                    emp.HireDate,
                    emp.IsActive,
                    emp.CreatedAt,
                    emp.UpdatedAt
                });

                return result;
            }
            catch(Exception ex)
            {
                throw ex;
                return null;
            }
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Employee>(
                "SELECT E.Id, E.FirstName, E.LastName, E.Email, E.Phone, E.Department, E.Position, E.HireDate ,E.EmployeeCode, Role FROM Employees AS E LEFT JOIN USERS AS U ON E.Id = U.EmployeeId WHERE E.Id = @Id", new { Id = id });
        }

        public async Task<Employee> CreateAsync(Employee employee)
        {
            using var conn = _context.CreateConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                var employeeSql = @"
            INSERT INTO Employees 
            (EmployeeCode, FirstName, LastName, Email, Phone, Department, Position, HireDate, IsActive, CreatedAt, UpdatedAt)
            VALUES 
            (@EmployeeCode, @FirstName, @LastName, @Email, @Phone, @Department, @Position, @HireDate, 1, GETDATE(), GETDATE());
            SELECT CAST(SCOPE_IDENTITY() AS INT)";

                var employeeId = await conn.QuerySingleAsync<int>(
                    employeeSql, employee, transaction);

                employee.Id = employeeId;

                 var userSql = @"
            INSERT INTO Users (EmployeeId, Username, PasswordHash, CreatedAt, Role)
            VALUES (@EmployeeId, @Username, @PasswordHash, GETDATE(), @Role)";

                var hash = _jwtService.HashPassword(employee.PassWord);
                var userParams = new
                {
                    EmployeeId = employeeId,
                    Username = employee.EmployeeCode,  
                    PasswordHash = hash,
                    Role = employee.Role
                };

                await conn.ExecuteAsync(userSql, userParams, transaction);

                transaction.Commit();
                return employee;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<Employee?> UpdateAsync(int id, Employee employee)
        {

            using var conn = _context.CreateConnection();
            using var transaction = conn.BeginTransaction();

            try
            { 
                var sql = @"
                UPDATE Employees SET
                    EmployeeCode = @EmployeeCode,
                    FirstName = @FirstName,
                    LastName = @LastName,
                    Email = @Email,
                    Phone = @Phone,
                    Department = @Department,
                    Position = @Position, 
                    HireDate = @HireDate,
                    UpdatedAt = GETDATE()
                WHERE Id = @Id ;



                UPDATE USERS SET Role=@Role , UserName = @EmployeeCode WHERE EmployeeId = @Id;";

                employee.Id = id;
                var rows = await conn.ExecuteAsync(sql, employee, transaction); 

                transaction.Commit();
                return rows > 0 ? await GetByIdAsync(id) : null;
            }
            catch
            {
                transaction.Rollback();
                throw;
            } 
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _context.CreateConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                var rows = await conn.ExecuteAsync(
                    @"UPDATE Employees  SET IsActive = 0  WHERE Id = @Id;

              UPDATE Users  SET IsActive = 0  WHERE EmployeeId = @Id;",
                    new { Id = id },
                    transaction);

                transaction.Commit();
                return rows > 0;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            using var conn = _context.CreateConnection();
            var sql = excludeId.HasValue
                ? "SELECT COUNT(1) FROM Employees WHERE Email = @Email AND IsActive = 1 AND Id != @ExcludeId"
                : "SELECT COUNT(1) FROM Employees WHERE Email = @Email AND IsActive = 1";
            var count = await conn.QuerySingleAsync<int>(sql, new { Email = email, ExcludeId = excludeId });
            return count > 0;
        }

        public async Task<bool> EmployeeCodeExistsAsync(string EmployeeCode, int? excludeId = null)
        {
            using var conn = _context.CreateConnection();
            var sql = excludeId.HasValue
                ? "SELECT COUNT(1) FROM Employees WHERE EmployeeCode = @EmployeeCode AND IsActive = 1 AND Id != @ExcludeId"
                : "SELECT COUNT(1) FROM Employees WHERE EmployeeCode = @EmployeeCode AND IsActive = 1";
            var count = await conn.QuerySingleAsync<int>(sql, new { EmployeeCode = EmployeeCode, ExcludeId = excludeId });
            return count > 0;
        }
    }
}
