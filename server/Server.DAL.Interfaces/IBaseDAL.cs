using Server.Models.Request;
using Server.Models.Response;
using System.Linq.Expressions;

namespace Server.DAL.Interfaces
{
    public interface IBaseDAL<T> : IDisposable where T : class
    {
        Task<List<T>> FindAllAsync();
        Task<T?> FindFirstOrDefaultBySpecificProperties(Expression<Func<T, bool>> properties);
        Task<List<T>> FindItemsBySpecificPropertiesAsync(Expression<Func<T, bool>> properties);
        Task<PageResponse<T>> FindPagedAsync(
            PageRequest pageRequest,
            Expression<Func<T, bool>>? filter = null,
            Dictionary<string, Expression<Func<T, object>>>? sortColumns = null,
            params Expression<Func<T, string>>[]? searchableFields);
        Task AddAsync(T item);
        Task AddRangeAsync(List<T> items);
        void Update(T item);
        void UpdateForSpecificProperties(T entity, params Expression<Func<T, object>>[] properties);
        void UpdateRangeForSpecificProperties(Dictionary<T, Expression<Func<T, object>>[]> items);
        Task SoftRemoveAsync(long id);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
    }
}