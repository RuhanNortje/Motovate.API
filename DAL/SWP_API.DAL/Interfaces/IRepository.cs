using System;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using SWP_API.Shared.BaseClasses;
using SWP_API.Shared.Interfaces;

namespace SWP_API.DAL.Interfaces
{
    public interface IRepository<TEntity> : IDisposable where TEntity : class, new()
    {

        DbContextTransaction Transaction { get; set; }

        TEntity Add(TEntity item, RequestBase requestBase);
        TEntity Remove(TEntity item, RequestBase requestBase);
        TEntity Update(object key, TEntity item, RequestBase requestBase);
        IQueryable<TEntity> GetAll();
        TEntity Get(object key);
        TEntity SearchFirst(Expression<Func<TEntity, bool>> predicate);
        IQueryable<TEntity> SearchFor(Expression<Func<TEntity, bool>> predicate);
    }
}
