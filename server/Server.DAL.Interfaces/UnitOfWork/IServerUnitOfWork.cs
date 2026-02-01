namespace Server.DAL.Interfaces.UnitOfWork
{
    public interface IServerUnitOfWork : IUnitOfWork
    {
        IUserDAL UserDAL { get; }
    }
}