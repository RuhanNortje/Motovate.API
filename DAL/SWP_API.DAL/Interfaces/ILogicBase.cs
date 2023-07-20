using System;
using SWP_API.Shared.RequestObjects;
using SWP_API.Shared.ResponseObjects;

namespace SWP_API.DAL.Interfaces
{
    public interface ILogicBase<TDto, TEntity> : IDisposable where TDto : class, new() where TEntity : class, new()
    {
        IRepository<TEntity> Repository { get; set; }

        CreateResponse<TDto> Create(CreateRequest<TDto> request);

        DeleteResponse<TDto> Delete(DeleteRequest<TDto> request);

        UpdateResponse<TDto> Update(UpdateRequest<TDto> request);

        GetAllResponse<TDto> GetAll(GetAllRequest<TDto> request);

        GetByIdResponse<TDto> GetById(GetByIdRequest<TDto> request);

        SearchFirstResponse<TDto> SearchFirst(SearchFirstRequest<TEntity> request);

        SearchForResponse<TDto> SearchFor(SearchForRequest<TEntity> request);

        GetAllPagedResponse<TDto> GetAllPaged(GetAllPagedRequest<TDto> request);

        GetAllPagedAndFilteredResponse<TDto> GetAllPagedAndFiltered(GetAllPagedAndFilteredRequest<TDto> request);

        TEntity MapToModel(TDto dto);
        TDto MapToDto(TEntity model);
    }
}
