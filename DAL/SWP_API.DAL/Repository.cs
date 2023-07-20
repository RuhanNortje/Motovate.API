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

        public virtual TEntity Get(object key)
        {
            return DbSet.Find(key);
        }

        public virtual IQueryable<TEntity> GetAll()
        {
            return DbSet;
        }

        public TEntity SearchFirst(Expression<Func<TEntity, bool>> predicate)
        {
            return DbSet.FirstOrDefault(predicate);
        }

        public IQueryable<TEntity> SearchFor(Expression<Func<TEntity, bool>> predicate)
        {
            return DbSet.Where(predicate);
        }

        public virtual TEntity Add(TEntity item, RequestBase requestBase)
        {
            Context.DbSet.Add(item);
            SaveChanges(requestBase);
            return item;
        }

        public virtual TEntity Remove(TEntity item, RequestBase requestBase)
        {
            Context.DbSet.Attach(item);
            Context.DbSet.Remove(item);
            SaveChanges(requestBase);
            return item;
        }

        public virtual TEntity Update(object key, TEntity item, RequestBase requestBase)
        {
            var target = Get(key);
            UpdateIfDifferent(target, item);
            SaveChanges(requestBase);
            return item;
        }

        public virtual void SaveChanges(RequestBase request)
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

        public void UpdateIfDifferent(TEntity target, TEntity source)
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
                    targetValue = GetPropValue(target, prop.Name);
                    sourceValue = GetPropValue(source, prop.Name);

                    if (targetValue == null && sourceValue == null) continue;

                    if (targetValue == null || !targetValue.Equals(sourceValue))
                    {
                        SetPropertyValue(target, prop.Name, sourceValue);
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

        public static object GetPropValue(object src, string propName)
        {
            object result = null;
            try
            {
                return result = src.GetType().GetProperty(propName)?.GetValue(src, null);
            }
            catch (Exception e)
            {
                var errorMessage = e.Message + $@"Exception caught in GetPropValue, In Repository.cs. Property name {propName}, Value is null {result}";
                Shared.Handlers.ErrorHandler.LogException(new Exception(errorMessage));
                return null;
            }
        }

        public static void SetPropertyValue(object obj, string propName, object value)
        {
            try
            {
                obj.GetType().GetProperty(propName)?.SetValue(obj, value, null);
            }
            catch (Exception e)
            {
                Shared.Handlers.ErrorHandler.LogException(e);
            }
        }


        public Repository<TEntity> SaveAndContinue(RequestBase request)
        {
            try
            {
                SaveChanges(request);
            }
            catch (DbEntityValidationException dbEx)
            {
                var errorMessages = dbEx.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => x.ErrorMessage);

                // Join the list to a single string.
                var fullErrorMessage = string.Join("; ", errorMessages);

                // Combine the original exception message with the new one.
                var exceptionMessage = string.Concat(dbEx.Message, " The validation errors are: ", fullErrorMessage);

                // Throw a new DbEntityValidationException with the improved exception message.
                Shared.Handlers.ErrorHandler.LogException(new DbEntityValidationException(exceptionMessage, dbEx.EntityValidationErrors));
            }
            return this;
        }



        public Repository<TEntity> BeginTransaction()
        {
            Transaction = Context.AuditDbContext.Database.BeginTransaction();
            return this;
        }

        public bool EndTransaction(RequestBase request)
        {
            SaveChanges(request);
            Transaction.Commit();
            return true;
        }

        public void RollBack()
        {
            Transaction.Rollback();
            Dispose();
        }

        public void Dispose()
        {
            Transaction?.Dispose();
            Context?.Dispose();
        }

        /*
     var status = BeginTransaction()
                // First Part
                .DoInsert(entity1)
                .DoInsert(entity2)
                .DoInsert(entity3)
                .DoInsert(entity4)
                .SaveAndContinue()
                // Second Part
                .DoInsert(statusMessage.SetPropertyValue(message => message.Message, $"Just got new message {entity1.Name}"))
            .EndTransaction();
         */

        public virtual void SetValues(int id, TEntity newObject, RequestBase requestBase)
        {
            var existingObject = Get(new GetByIdRequest<TEntity>(id));
            Context.AuditDbContext.Entry(existingObject).CurrentValues.SetValues(newObject);
            SaveChanges(requestBase);
        }


    }

}
