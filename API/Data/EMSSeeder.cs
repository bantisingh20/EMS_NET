using API.Helpers;
using Dapper;

namespace API.Data
{
    public class EMSSeeder
    {
        private readonly DapperContext _context;

        public EMSSeeder(DapperContext context)
        {
            _context = context;
        }

        public void Seed()
        {
            using var connection = _context.CreateConnection();

 
            var createEmployeesTable = @"
        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Employees' AND xtype='U')
        BEGIN
            CREATE TABLE Employees (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                FirstName NVARCHAR(100) NOT NULL,
                LastName NVARCHAR(100) NOT NULL,
                Email NVARCHAR(150) NOT NULL,
                Phone NVARCHAR(50),
                Department NVARCHAR(100),
                Position NVARCHAR(100),
                HireDate DATE,
                IsActive BIT DEFAULT 1,
                CreatedAt DATETIME DEFAULT GETDATE(),
                UpdatedAt DATETIME NULL,
                EmployeeCode NVARCHAR(50) NULL
            );
        END";

            connection.Execute(createEmployeesTable);

 
            var createUsersTable = @"
        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
        BEGIN
            CREATE TABLE Users (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                EmployeeId INT NOT NULL,
                Username NVARCHAR(100) NOT NULL,
                PasswordHash NVARCHAR(255) NOT NULL,
                IsActive BIT DEFAULT 1,
                CreatedAt DATETIME DEFAULT GETDATE(),
                Role NVARCHAR(50),
                FOREIGN KEY (EmployeeId) REFERENCES Employees(Id)
            );
        END";

            connection.Execute(createUsersTable);

 
            var employeeExists = connection.ExecuteScalar<int>(
                "SELECT COUNT(1) FROM Employees WHERE Email = @Email",
                new { Email = "superadmin@gmail.com" });

            if (employeeExists == 0)
            {
                connection.Execute(@"
                INSERT INTO Employees
                (EmployeeCode, FirstName, LastName, Email, Phone, Department, Position, HireDate, IsActive, CreatedAt, UpdatedAt)
                VALUES
                (@EmployeeCode, @FirstName, @LastName, @Email, @Phone, @Department, @Position, @HireDate, 1, GETDATE(), GETDATE())",
                    new
                    {
                        EmployeeCode = "E01",
                        FirstName = "SuperAdmin",
                        LastName = "Doe",
                        Email = "superadmin@gmail.com",
                        Phone = "555-0101",
                        Department = "Engineering",
                        Position = "Senior Developer",
                        HireDate = new DateTime(2021, 3, 15)
                    });
            }

 
            var userExists = connection.ExecuteScalar<int>(
                "SELECT COUNT(1) FROM Users WHERE Username = @Username",
                new { Username = "superadmin" });

            if (userExists == 0)
            {
                var employeeId = connection.ExecuteScalar<int>(
                    "SELECT Id FROM Employees WHERE Email = @Email",
                    new { Email = "superadmin@gmail.com" });

                connection.Execute(@"
                INSERT INTO Users
                (EmployeeId, Username, PasswordHash, CreatedAt, Role)
                VALUES
                (@EmployeeId, @Username, @PasswordHash, GETDATE(), @Role)",
                    new
                    {
                        EmployeeId = employeeId,
                        Username = "superadmin",
                        PasswordHash = "pmWkWSBCL51Bfkhn79xPuKBKHz//H6B+mY6G9/eieuM=",
                        Role = "superadmin"
                    });
            }
        }
    }
}
