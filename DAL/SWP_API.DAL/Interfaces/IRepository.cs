using System;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks; // Added for asynchronous support
using SWP_API.Shared.BaseClasses;
using SWP_API.Shared.Interfaces;

namespace SWP_API.DAL.Interfaces
{
    public interface IRepository<TEntity> : IDisposable where TEntity : class, new()
    {
        DbContextTransaction Transaction { get; set; }

        Task<TEntity> AddAsync(TEntity item, RequestBase requestBase);
        Task<TEntity> RemoveAsync(TEntity item, RequestBase requestBase);
        Task<TEntity> UpdateAsync(object key, TEntity item, RequestBase requestBase);
        Task<IQueryable<TEntity>> GetAllAsync();
        Task<TEntity> GetAsync(object key);
        Task<TEntity> SearchFirstAsync(Expression<Func<TEntity, bool>> predicate);
        //Task<IQueryable<TEntity>> SearchForAsync(Expression<Func<TEntity, bool>> predicate);
    }
}
