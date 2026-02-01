using Microsoft.Extensions.DependencyInjection;
using Server.DAL.Interfaces.UnitOfWork;

namespace Server.DAL.Implementations.UnitOfWork
{
    public class UnitOfWorkProvider : IUnitOfWorkProvider
    {
        private IServiceProvider _serviceProvider;

        public UnitOfWorkProvider(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IServerUnitOfWork Begin()
        {
            return (IServerUnitOfWork) _serviceProvider.GetRequiredService(typeof(IServerUnitOfWork));
        }
    }
}  