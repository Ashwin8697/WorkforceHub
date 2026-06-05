using WorkforceHub.Core.DTOs;

namespace WorkforceHub.Core.Interfaces
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(LoginRequestDto loginRequest);
    }
}