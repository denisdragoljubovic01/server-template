using Microsoft.EntityFrameworkCore;
using Server.DAL.Implementations.Context;
using Server.DAL.Interfaces;
using Server.Models.Entity;
using Server.Models.Request;
using Server.Models.Response;
using System.Linq.Expressions;

namespace Server.DAL.Implementations
{
    public class BaseDAL<T> : BaseDAL, IBaseDAL<T> where T : class, IEntity
    {
        protected DbSet<T> _dbSet { get; private set; }

        public override void SetContext(AppDbContext appDbContext)
        {
            if (_isContextSet)
            {
                return;
            }

            base.SetContext(appDbContext);
            _dbSet = appDbContext.Set<T>();
        }

        public virtual void Dispose()
        {
            _appDbContext?.Dispose();
        }

        public virtual async Task<List<T>> FindAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public virtual async Task<T?> FindFirstOrDefaultBySpecificProperties(Expression<Func<T, bool>> properties)
        {
            return await _dbSet.FirstOrDefaultAsync(properties);
        }

        public virtual async Task<List<T>> FindItemsBySpecificPropertiesAsync(Expression<Func<T, bool>> properties)
        {
            return await _dbSet.Where(properties).ToListAsync();
        }

        public virtual async Task<PageResponse<T>> FindPagedAsync(
           PageRequest pageRequest,
           Expression<Func<T, bool>>? filter = null,
           Dictionary<string, Expression<Func<T, object>>>? sortColumns = null,
           params Expression<Func<T, string>>[]? searchableFields)
        {
            IQueryable<T> query = _dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (!string.IsNullOrEmpty(pageRequest.TextSearch) && searchableFields != null && searchableFields.Length > 0)
            {
                Expression? combined = null;
                ParameterExpression parameter = Expression.Parameter(typeof(T), "x");

                foreach (var field in searchableFields)
                {
                    var body = Expression.Invoke(field, parameter);
                    var toLower = Expression.Call(body, typeof(string).GetMethod("ToLower", Type.EmptyTypes)!);
                    var contains = Expression.Call(toLower, "Contains", Type.EmptyTypes, Expression.Constant(pageRequest.TextSearch));

                    combined = combined == null ? contains : Expression.OrElse(combined, contains);
                }

                var lambda = Expression.Lambda<Func<T, bool>>(combined!, parameter);
                query = query.Where(lambda);
            }

            int totalRows = await query.CountAsync();

            if (totalRows == 0)
            {
                return new PageResponse<T>();
            }

            if (sortColumns != null && sortColumns.TryGetValue(pageRequest.SortField ?? "", out var column))
            {
                query = pageRequest.OrderIndicator == 1
                    ? query.OrderBy(column)
                    : query.OrderByDescending(column);
            }

            var rows = await query
                .Skip((pageRequest.PageNumber - 1) * pageRequest.PageSize)
                .Take(pageRequest.PageSize)
                .ToListAsync();

            return new PageResponse<T>
            {
                TotalRows = totalRows,
                Rows = rows
            };
        }

        public virtual async Task AddAsync(T item)
        {
            await _dbSet.AddAsync(item);
        }

        public virtual async Task AddRangeAsync(List<T> items)
        {
            await _dbSet.AddRangeAsync(items);
        }

        public virtual void Update(T item)
        {
            _dbSet.Update(item);
        }

        public virtual void UpdateRange(IEnumerable<T> items)
        {
            _dbSet.UpdateRange(items);
        }

        public virtual void UpdateForSpecificProperties(T entity, params Expression<Func<T, object>>[] properties)
        {
            _appDbContext.Attach(entity);
            var entry = _appDbContext.Entry(entity);

            foreach (var property in properties)
            {
                entry.Property(property).IsModified = true;
            }
        }

        public virtual void UpdateRangeForSpecificProperties(Dictionary<T, Expression<Func<T, object>>[]> items)
        {
            foreach (var item in items)
            {
                UpdateForSpecificProperties(item.Key, item.Value);
            }
        }

        public virtual async Task SoftRemoveAsync(long id)
        {
            var entity = await FindFirstOrDefaultBySpecificProperties(x => x.Id == id);

            if (entity != null)
            {
                _dbSet.Remove(entity);
            }
        }

        public virtual async Task SoftRemoveRangeAsync(IEnumerable<long> ids)
        {
            var entities = await _dbSet
                .Where(x => ids.Contains(EF.Property<long>(x, "Id")))
                .ToListAsync();

            if (entities.Count == 0)
                return;

            _dbSet.RemoveRange(entities);
        }

        public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AnyAsync(predicate);
        }

        public virtual async Task<int> CountAsync(Expression<Func<T, bool>>? predicate)
        {
            IQueryable<T> query = _dbSet;

            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            return await query.CountAsync();
        }
    }

    public class BaseDAL
    {
        protected AppDbContext _appDbContext { get; private set; }
        protected bool _isContextSet = false;
    
        public virtual void SetContext(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
            _isContextSet = true;
        }
    }
}