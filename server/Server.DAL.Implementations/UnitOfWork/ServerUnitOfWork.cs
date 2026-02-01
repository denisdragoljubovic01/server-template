using Server.Common.Services.UserService;
using Server.DAL.Implementations.Context;
using Server.DAL.Interfaces;
using Server.DAL.Interfaces.UnitOfWork;

namespace Server.DAL.Implementations.UnitOfWork
{
    public class ServerUnitOfWork: UnitOfWork, IServerUnitOfWork
    {
        public ServerUnitOfWork(AppDbContext context, IUserService userService) : base(context, userService)
        {

        }

        public IUserDAL UserDAL => GetOrInitDAL<UserDAL>();
    }
}