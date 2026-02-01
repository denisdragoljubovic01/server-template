using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Server.Common.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? GetEmail()
        {
            return _httpContextAccessor?.HttpContext?.User.FindFirst(ClaimTypes.Email)?.Value;

        }

        public long GetCurrentUserId()
        {
            if (_httpContextAccessor.HttpContext != null)
            {
                var id = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier);

                if (id != null)
                {
                    return long.Parse(id.Value);
                }
            }

            return -1;
        }

        public string? GetUserFullName()
        {
            return _httpContextAccessor?.HttpContext?.User.FindFirst(ClaimTypes.Name)?.Value;
        }
    }
}