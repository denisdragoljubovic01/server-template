using Server.Models.Entity;
using Server.Models.Request.Auth;
using Server.Models.Response;

namespace Server.BL.Interfaces
{
    public interface IAuthBL
    {
        Task<Response<LoginResponse>> LoginAsync(LoginRequest loginRequest);
        Task<Response<object>> SendResetTokenAsync(SendResetTokenRequest resetTokenRequest);
        Task<Response<object>> ResetPasswordAsync(ResetPasswordRequest resetPasswordRequest);
    }
}