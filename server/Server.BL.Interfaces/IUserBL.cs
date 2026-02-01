using Server.Models.Entity;
using Server.Models.Request.User;
using Server.Models.Response;

namespace Server.BL.Interfaces
{
    public interface IUserBL
    {
        Task<Response<object>> AddUserAsync(AddUserRequest addUserRequest);
    }
}