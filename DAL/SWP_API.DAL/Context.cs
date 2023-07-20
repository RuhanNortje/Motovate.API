using System;
using System.Data.Entity;
using SWP_API.DAL.Interfaces;

namespace SWP_API.DAL
{
    public class Context<TEntity> : IContext<TEntity> where TEntity : class
    {
        public DbSet<TEntity> DbSet { get; set; }
        public DbContext AuditDbContext { get; set; }

        public Context()
        {
            AuditDbContext = AuditDbContext ?? new SWPEntities();
            DbSet = AuditDbContext.Set<TEntity>();
        }

        public Context(DbContext auditDbContext)
        {
            AuditDbContext = auditDbContext ?? new SWPEntities();
            DbSet = AuditDbContext.Set<TEntity>();
        }

        void IDisposable.Dispose()
        {
            AuditDbContext.Dispose();
        }
    }
}
