using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.Shared.Extensions;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.BL
{
    public class DataHandlerBase<TEntity>
    {
        public async Task<bool> UpdateIfDifferent(TEntity intendedTarget, TEntity source)
        {

            using (var data = new SWPEntities())
            {

                PropertyInfo property = null;
                object targetValue = null;
                object sourceValue = null;
                var target = data.Set(intendedTarget.GetType()).Find(intendedTarget.GetType().GetProperty("ID").GetValue(intendedTarget));
                try
                {
                    foreach (var prop in target.GetType().GetProperties())
                    {
                        property = prop;
                        if (data.Entry(target).Member(prop.Name) is DbReferenceEntry) continue;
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
                            data.Entry(target).Property(prop.Name).IsModified = true;
                        }
                    }
                    
                    var saveResult = await data.SaveChangesAsync();

                    return true;
                }
                catch (Exception e)
                {
                    var errorMessage = e.Message + e.InnerException + $@"Exception caught in UpdateIfDifferent, Repository.cs. Property name {property?.Name}, targetValue {targetValue?.ToString()}, sourceValue {sourceValue?.ToString()}";
                    Shared.Handlers.ErrorHandler.LogException(new Exception(errorMessage));
                    return false;
                }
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
    }
}
