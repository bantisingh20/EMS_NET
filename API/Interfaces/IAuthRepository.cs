using API.DTOs;
using API.Models;

namespace API.Interfaces
{
    public interface IAuthRepository
    { 
        Task<string?> LoginAsync(LoginRequestDto request); 
    }
}
