using Authentication.Models.DTOs;

namespace Authentication.Services.IAuthService
{
    public interface IAuth
    {
        Task<object> Register(RegisterRequestDto registerRequestDto);
        Task<object> AssignRole(string UserName, string RoleName);
    }
}
