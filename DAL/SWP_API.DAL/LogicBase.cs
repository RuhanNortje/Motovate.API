using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using SWP_API.DAL.Interfaces;
using SWP_API.Shared.RequestObjects;
using SWP_API.Shared.ResponseObjects;
using SWP_API.Shared.Utilities;

namespace SWP_API.DAL
{
    public class LogicBase<TDto, TEntity> : ILogicBase<TDto, TEntity> where TDto : class, new() where TEntity : class, new()
    {
        public IRepository<TEntity> Repository { get; set; } = new Repository<TEntity>();

        public virtual async Task<CreateResponse<TDto>> CreateAsync(CreateRequest<TDto> request)
        {
            using (Repository = new Repository<TEntity>())
            {
                var response = new CreateResponse<TDto>();
                try
                {
                    var model = MapToModel(request.Item);
                    var result = await Repository.AddAsync(model, request.RequestBase);
                    if (result != null)
                    {
                        response.Item = MapToDto(result);
                        response.IsSuccess = true;
                        return response;
                    }

                    response.Item = new TDto();
                    response.IsSuccess = false;
                    return response;
                }
                catch (DbEntityValidationException dbx)
                {
                    // Retrieve the error messages as a list of strings.
                    var errorMessages = dbx.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => x.ErrorMessage);

                    // Join the list to a single string.
                    var fullErrorMessage = string.Join("; ", errorMessages);

                    // Combine the original exception message with the new one.
                    var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

                    // Throw a new DbEntityValidationException with the improved exception message.
                    throw new Exception(exceptionMessage);
                }
                catch (Exception ex)
                {
                    Shared.Handlers.ErrorHandler.LogException(ex);

                    response.IsSuccess = false;

                    return response;
                }
            }
        }

        public virtual async Task<DeleteResponse<TDto>> DeleteAsync(DeleteRequest<TDto> request)
        {
            using (Repository = new Repository<TEntity>())
            {
                var response = new DeleteResponse<TDto>();
                try
                {
                    var result = await Repository.RemoveAsync(MapToModel(request.Item), request.RequestBase);
                    if (result != null)
                    {
                        response.Item = MapToDto(result);
                        response.IsSuccess = true;
                        return response;
                    }

                    response.Item = new TDto();
                    response.IsSuccess = false;
                    return response;
                }
                catch (DbEntityValidationException dbx)
                {
                    // Retrieve the error messages as a list of strings.
                    var errorMessages = dbx.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => x.ErrorMessage);

                    // Join the list to a single string.
                    var fullErrorMessage = string.Join("; ", errorMessages);

                    // Combine the original exception message with the new one.
                    var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

                    // Throw a new DbEntityValidationException with the improved exception message.
                    throw new Exception(exceptionMessage);
                }
                catch (Exception ex)
                {
                    Shared.Handlers.ErrorHandler.LogException(ex);

                    response.IsSuccess = false;

                    return response;
                }
            }
        }

        public virtual async Task<UpdateResponse<TDto>> UpdateAsync(UpdateRequest<TDto> request)
        {
            using (Repository = new Repository<TEntity>())
            {
                var response = new UpdateResponse<TDto>();
                try
                {
                    var result = await Repository.UpdateAsync(request.Key, MapToModel(request.Item), request.RequestBase);
                    if (result != null)
                    {
                        response.Item = MapToDto(result);
                        response.IsSuccess = true;
                        return response;
                    }

                    response.Item = new TDto();
                    response.IsSuccess = false;
                    return response;
                }
                catch (DbEntityValidationException dbx)
                {
                    // Retrieve the error messages as a list of strings.
                    var errorMessages = dbx.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => x.ErrorMessage);

                    // Join the list to a single string.
                    var fullErrorMessage = string.Join("; ", errorMessages);

                    // Combine the original exception message with the new one.
                    var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

                    // Throw a new DbEntityValidationException with the improved exception message.
                    throw new Exception(exceptionMessage);
                }
                catch (Exception ex)
                {
                    Shared.Handlers.ErrorHandler.LogException(ex);

                    response.IsSuccess = false;

                    return response;
                }
            }
        }

        public virtual async Task<GetAllResponse<TDto>> GetAllAsync(GetAllRequest<TDto> request)
        {
            using (Repository = new Repository<TEntity>())
            {
                var response = new GetAllResponse<TDto> { IsSuccess = false, ItemList = null };
                try
                {
                    var results = new List<TDto>();
                    var models = await Repository.GetAllAsync();
                    if (models.Any())
                    {
                        results.AddRange(models.Select(model => MapToDto(model)));
                        response.ItemList = results;
                        return response;
                    }

                    response.FriendlyErrorMessage = "Search yielded no results.";
                    response.ItemList = new List<TDto>();
                    return response;
                }
                catch (DbEntityValidationException dbx)
                {
                    // Retrieve the error messages as a list of strings.
                    var errorMessages = dbx.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => x.ErrorMessage);

                    // Join the list to a single string.
                    var fullErrorMessage = string.Join("; ", errorMessages);

                    // Combine the original exception message with the new one.
                    var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

                    // Throw a new DbEntityValidationException with the improved exception message.
                    throw new Exception(exceptionMessage);
                }
                catch (Exception ex)
                {
                    Shared.Handlers.ErrorHandler.LogException(ex);

                    response.IsSuccess = false;

                    return response;
                }
            }
        }

        public virtual async Task<GetByIdResponse<TDto>> GetByIdAsync(GetByIdRequest<TDto> request)
        {
            using (Repository = new Repository<TEntity>())
            {
                var response = new GetByIdResponse<TDto>();
                try
                {
                    var result = await Repository.GetAsync(request.Key);
                    if (result != null)
                    {
                        response.Item = MapToDto(result);
                        response.IsSuccess = true;
                        return response;
                    }

                    response.Item = new TDto();
                    response.IsSuccess = false;
                    return response;
                }
                catch (DbEntityValidationException dbx)
                {
                    // Retrieve the error messages as a list of strings.
                    var errorMessages = dbx.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => x.ErrorMessage);

                    // Join the list to a single string.
                    var fullErrorMessage = string.Join("; ", errorMessages);

                    // Combine the original exception message with the new one.
                    var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

                    // Throw a new DbEntityValidationException with the improved exception message.
                    throw new Exception(exceptionMessage);
                }
                catch (Exception ex)
                {
                    Shared.Handlers.ErrorHandler.LogException(ex);

                    response.IsSuccess = false;

                    return response;
                }
            }
        }

        public virtual async Task<SearchFirstResponse<TDto>> SearchFirstAsync(SearchFirstRequest<TEntity> request)
        {
            using (Repository = new Repository<TEntity>())
            {
                var response = new SearchFirstResponse<TDto> { IsSuccess = false, Item = null };
                try
                {
                    if (Repository != null)
                    {
                        response.Item = MapToDto(await Repository.SearchFirstAsync(request.Predicate.ToExpression<Func<TEntity, bool>>()));
                        response.IsSuccess = true;
                        return response;
                    }

                    response.FriendlyErrorMessage = "Response returned no results.";
                    response.Item = new TDto();
                    return response;
                }
                catch (DbEntityValidationException dbx)
                {
                    // Retrieve the error messages as a list of strings.
                    var errorMessages = dbx.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => x.ErrorMessage);

                    // Join the list to a single string.
                    var fullErrorMessage = string.Join("; ", errorMessages);

                    // Combine the original exception message with the new one.
                    var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

                    // Throw a new DbEntityValidationException with the improved exception message.
                    throw new Exception(exceptionMessage);
                }
                catch (Exception ex)
                {
                    Shared.Handlers.ErrorHandler.LogException(ex);

                    response.IsSuccess = false;

                    return response;
                }
            }
        }

        //public virtual async Task<SearchForResponse<TDto>> SearchForAsync(SearchForRequest<TEntity> request)
        //{
        //    using (Repository = new Repository<TEntity>())
        //    {
        //        var response = new SearchForResponse<TDto> { IsSuccess = false, ItemList = null };
        //        try
        //        {
        //            var results = new List<TDto>();
        //            var models = await Repository.SearchForAsync(request.Predicate.ToExpression<Func<TEntity, bool>>());
        //            if (models.Any())
        //            {
        //                results.AddRange(models.Select(model => MapToDto(model)));
        //                response.ItemList = results;
        //            }

        //            response.FriendlyErrorMessage = "Search yielded no results.";
        //            response.ItemList = new List<TDto>();
        //            return response;
        //        }
        //        catch (DbEntityValidationException dbx)
        //        {
        //            // Retrieve the error messages as a list of strings.
        //            var errorMessages = dbx.EntityValidationErrors
        //                .SelectMany(x => x.ValidationErrors)
        //                .Select(x => x.ErrorMessage);

        //            // Join the list to a single string.
        //            var fullErrorMessage = string.Join("; ", errorMessages);

        //            // Combine the original exception message with the new one.
        //            var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

        //            // Throw a new DbEntityValidationException with the improved exception message.
        //            throw new Exception(exceptionMessage);
        //        }
        //        catch (Exception ex)
        //        {
        //            Shared.Handlers.ErrorHandler.LogException(ex);

        //            response.IsSuccess = false;

        //            return response;
        //        }
        //    }
        //}

        //public virtual async Task<List<TDto>> SearchForAsync(Expression<Func<TEntity, bool>> predicate)
        //{
        //    using (Repository = new Repository<TEntity>())
        //    {
        //        var response = new List<TDto>();
        //        try
        //        {
        //            var models = await Repository.SearchForAsync(predicate);
        //            if (models.Any())
        //            {
        //                response.AddRange(models.Select(model => MapToDto(model)));
        //            }

        //            return response;
        //        }
        //        catch (DbEntityValidationException dbx)
        //        {
        //            // Retrieve the error messages as a list of strings.
        //            var errorMessages = dbx.EntityValidationErrors
        //                .SelectMany(x => x.ValidationErrors)
        //                .Select(x => x.ErrorMessage);

        //            // Join the list to a single string.
        //            var fullErrorMessage = string.Join("; ", errorMessages);

        //            // Combine the original exception message with the new one.
        //            var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

        //            // Throw a new DbEntityValidationException with the improved exception message.
        //            throw new Exception(exceptionMessage);
        //        }
        //        catch (Exception ex)
        //        {
        //            Shared.Handlers.ErrorHandler.LogException(ex);
        //            return null;
        //        }
        //    }
        //}

        public TEntity MapToModel(TDto dto) => PropertyCopier<TDto, TEntity>.MapToModel(dto);
        public TDto MapToDto(TEntity model) => PropertyCopier<TDto, TEntity>.MapToDto(model);

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Repository?.Dispose();
            }
        }
        public async Task DisposeAsync()
        {
            if (Repository != null)
            {
                Repository.Dispose();
            }
        }

        public void Dispose()
        {
            //throw new NotImplementedException();
        }
    }
}
