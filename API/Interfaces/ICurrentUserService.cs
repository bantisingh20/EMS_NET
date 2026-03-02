namespace API.Interfaces
{
    public interface ICurrentUserService
    {
        int EmployeeId { get; } 
        string Email { get; }
        string ContactNo { get; } 
        string Roles { get; }
        string FullName { get; }
    }
}
