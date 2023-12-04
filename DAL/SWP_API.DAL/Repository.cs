using SWP_API.DAL.Interfaces;
using SWP_API.Shared.BaseClasses;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.RequestObjects;
using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;

namespace SWP_API.DAL
{
    public class Repository<TEntity> : IRepository<TEntity>, IDisposable where TEntity : class, new()
    {
        protected DbSet<TEntity> DbSet { get; }
        public IContext<TEntity> Context { get; set; }
        public DbContextTransaction Transaction { get; set; }

        public Repository()
        {
            Context = new Context<TEntity>();
            Context.AuditDbContext.Database.CommandTimeout = 300;
            DbSet = Context.AuditDbContext.Set<TEntity>();
        }

        public Repository(IContext<TEntity> context)
        {
            Context = context;
            DbSet = context.AuditDbContext.Set<TEntity>();
        }

        public virtual async Task<TEntity> GetAsync(object key)
        {
            return await DbSet.FindAsync(key);
        }

        public virtual IQueryable<TEntity> GetAll()
        {
            return DbSet;
        }

        public async Task<TEntity> SearchFirstAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await DbSet.FirstOrDefaultAsync(predicate);
        }

        public virtual async Task<TEntity> AddAsync(TEntity item, RequestBase requestBase)
        {
            Context.DbSet.Add(item);
            await SaveChangesAsync(requestBase);
            return item;
        }

        public virtual async Task<TEntity> RemoveAsync(TEntity item, RequestBase requestBase)
        {
            Context.DbSet.Attach(item);
            Context.DbSet.Remove(item);
            await SaveChangesAsync(requestBase);
            return item;
        }

        public virtual async Task<TEntity> UpdateAsync(object key, TEntity item, RequestBase requestBase)
        {
            var target = await GetAsync(key);
            await UpdateIfDifferentAsync(target, item);
            await SaveChangesAsync(requestBase);
            return item;
        }

        public async Task SaveChangesAsync(RequestBase request)
        {
            try
            {

                //Context.AuditDbContext.AddAuditCustomField("IdChangedBy", request.LocalIdUser);
                //Context.AuditDbContext.AddAuditCustomField("Username", request.LocalUsername);
                //Context.AuditDbContext.AddAuditCustomField("IdDealer", request.LocalIdDealer);
                //Context.AuditDbContext.AddAuditCustomField("DealerName", request.LocalDealerName);
                //Context.AuditDbContext.AddAuditCustomField("IpAddress", request.Ip);
                //Context.AuditDbContext.AddAuditCustomField("UserAgent", request.UserAgent);
                //Context.AuditDbContext.AddAuditCustomField("Browser", request.Browser);
                //Context.AuditDbContext.AddAuditCustomField("BrowserVersion", request.BrowserVersion);
                //Context.AuditDbContext.AddAuditCustomField("IdWorkingAs", request.IdWorkingAs);
                //Context.AuditDbContext.AddAuditCustomField("WorkingAsUsername", request.WorkingAsUsername);

                Context.AuditDbContext.SaveChanges();
            }
            catch (DbEntityValidationException ex)
            {
                // Retrieve the error messages as a list of strings.
                var errorMessages = ex.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => x.ErrorMessage);

                // Join the list to a single string.
                var fullErrorMessage = string.Join("; ", errorMessages);

                // Combine the original exception message with the new one.
                var exceptionMessage = string.Concat(ex.Message, " The validation errors are: ", fullErrorMessage);

                // Throw a new DbEntityValidationException with the improved exception message.
                Shared.Handlers.ErrorHandler.LogException(new DbEntityValidationException(exceptionMessage, ex.EntityValidationErrors));
            }
            catch (Exception ex)
            {
                Shared.Handlers.ErrorHandler.LogException(ex);
            }
        }

        public async Task UpdateIfDifferentAsync(TEntity target, TEntity source)
        {
            PropertyInfo property = null;
            object targetValue = null;
            object sourceValue = null;

            try
            {
                foreach (var prop in target.GetType().GetProperties())
                {
                    property = prop;
                    if (Context.AuditDbContext.Entry(target).Member(prop.Name) is DbReferenceEntry) continue;
                    if (prop.PropertyType != typeof(byte[]))
                    {
                        if (prop.IsNonStringEnumerable()) continue;
                    }
                    targetValue = await GetPropValueAsync(target, prop.Name);
                    sourceValue = await GetPropValueAsync(source, prop.Name);

                    if (targetValue == null && sourceValue == null) continue;

                    if (targetValue == null || !targetValue.Equals(sourceValue))
                    {
                        await SetPropertyValueAsync(target, prop.Name, sourceValue);
                        Context.AuditDbContext.Entry(target).Property(prop.Name).IsModified = true;
                    }
                }
            }
            catch (Exception e)
            {
                var errorMessage = e.Message + e.InnerException + $@"Exception caught in UpdateIfDifferent, Repository.cs. Property name {property?.Name}, targetValue {targetValue?.ToString()}, sourceValue {sourceValue?.ToString()}";
                Shared.Handlers.ErrorHandler.LogException(new Exception(errorMessage));
            }
        }
        public static async Task<object> GetPropValueAsync(object src, string propName)
        {
            object result = null;
            try
            {
                return result = await Task.Run(() => src.GetType().GetProperty(propName)?.GetValue(src, null));
            }
            catch (Exception e)
            {
                var errorMessage = e.Message + $@"Exception caught in GetPropValueAsync, In Repository.cs. Property name {propName}, Value is null {result}";
                Shared.Handlers.ErrorHandler.LogException(new Exception(errorMessage));
                return null;
            }
        }
        public static async Task SetPropertyValueAsync(object obj, string propName, object value)
        {
            try
            {
                await Task.Run(() => obj.GetType().GetProperty(propName)?.SetValue(obj, value, null));
            }
            catch (Exception e)
            {
                Shared.Handlers.ErrorHandler.LogException(e);
            }
        }
        public void Dispose()
        {
            Transaction?.Dispose();
            Context?.Dispose();
        }

        public Task<IQueryable<TEntity>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        //public Task<IQueryable<TEntity>> SearchForAsync(Expression<Func<TEntity, bool>> predicate)
        //{
        //    return (Task<IQueryable<TEntity>>)DbSet.Where(predicate);
        //}
    }
}
