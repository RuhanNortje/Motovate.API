using System;
using System.Data.Entity;

namespace SWP_API.DAL.Interfaces
{
    public interface IContext<TEntity> : IDisposable where TEntity : class
    {
        DbSet<TEntity> DbSet { get; set; }
        DbContext AuditDbContext { get; set; }
    }
}
