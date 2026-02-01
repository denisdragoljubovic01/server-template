namespace Server.Common.Services.UserService
{
    public interface IUserService
    {
        long GetCurrentUserId();
        string? GetUserFullName();
        string? GetEmail();
    }
}