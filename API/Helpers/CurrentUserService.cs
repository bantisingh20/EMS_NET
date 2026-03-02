
using API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;

public class CurrentUserService : ICurrentUserService
{
    public int EmployeeId { get; private set; }
    public string Email { get; private set; }
    public string ContactNo { get; private set; }
    public string Roles { get; private set; }
    public string FullName { get; private set; }

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        var user = httpContextAccessor.HttpContext?.User;

        if (user?.Identity?.IsAuthenticated == true)
        {
            int.TryParse(user.FindFirst("EmployeeId")?.Value, out int employeeId);

            EmployeeId = employeeId;
            Email = user.FindFirst(ClaimTypes.Email)?.Value;
            ContactNo = user.FindFirst("ContactNo")?.Value;
            FullName = user.FindFirst(JwtRegisteredClaimNames.Name)?.Value;


            // Parse roles
            Roles = user.FindFirst("Role")?.Value;
        }
    }
}
