using Server.Models.Request;

namespace Server.UI.Interfaces
{
    public interface IUserUI
    {
        Task<string> AddUserAsync(AddUserRequest addUserRequest);
    }
}