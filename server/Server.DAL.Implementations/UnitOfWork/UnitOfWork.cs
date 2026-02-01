using Microsoft.EntityFrameworkCore;
using Server.Common.Services.UserService;
using Server.DAL.Implementations.Context;
using Server.DAL.Interfaces.UnitOfWork;

namespace Server.DAL.Implementations.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private Dictionary<Type, object>? _repositories;
        private readonly IUserService _userService;

        protected UnitOfWork(AppDbContext context, IUserService userService)
        {
            _context = context;
            _repositories = new Dictionary<Type, object>();
            _userService = userService;
        }

        public async Task SaveChangesAsync()
        {
            long userId = _userService.GetCurrentUserId();
            
            foreach(var entry in _context.ChangeTracker.Entries())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Property("CreatedOn").CurrentValue = DateTime.UtcNow;
                        entry.Property("ModifiedOn").CurrentValue = DateTime.UtcNow;

                        if(userId != -1)
                        {
                            entry.Property("CreatedById").CurrentValue = userId;
                        }

                        break;

                    case EntityState.Modified:
                        entry.Property("ModifiedOn").CurrentValue = DateTime.UtcNow;

                        if(userId != -1)
                        {
                            entry.Property("ModifiedById").CurrentValue = userId;
                        }

                        break;

                    case EntityState.Deleted:
                        entry.Property("DeletedOn").CurrentValue = DateTime.UtcNow;

                        if (userId == -1)
                        {
                            entry.Property("DeletedById").CurrentValue = userId;
                        }

                        entry.Property("IsDeleted").CurrentValue = true;
                        entry.State = EntityState.Modified;

                        break;
                }
            }

            await _context.SaveChangesAsync();
        }

        protected TDAL GetOrInitDAL<TDAL>() where TDAL : BaseDAL, new()
        {
            var type = typeof(TDAL);

            if(_repositories!.ContainsKey(type))
            {
                return (TDAL)_repositories[type];
            }

            var repository = new TDAL();
            repository.SetContext(_context);
            _repositories.Add(type, repository);

            return repository;
        }

        public void Dispose()
        {
            _repositories = null;
            _context.Dispose();
        }
    }
}