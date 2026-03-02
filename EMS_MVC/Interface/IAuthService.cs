using EMS_MVC.Models;

namespace EMS_MVC.Services
{
    public interface IAuthService
    {
        Task<ApiResponse<string>?> LoginAsync(string username, string password);
    }
 
}
