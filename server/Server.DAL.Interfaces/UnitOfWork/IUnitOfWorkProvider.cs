namespace Server.DAL.Interfaces.UnitOfWork
{
    public interface IUnitOfWorkProvider
    {
        IServerUnitOfWork Begin();
    }
}