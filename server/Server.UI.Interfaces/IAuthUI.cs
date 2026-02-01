using Server.Models.Request;
using Server.Models.Response;

namespace Server.UI.Interfaces
{
    public interface IAuthUI
    {
        Task<Response<LoginResponse>> LoginAsync(LoginRequest loginRequest);
    }
}