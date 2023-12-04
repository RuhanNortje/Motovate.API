using System;
using SWP_API.Shared.RequestObjects;
using SWP_API.Shared.ResponseObjects;
using System.Threading.Tasks; // Added for asynchronous support

namespace SWP_API.DAL.Interfaces
{
    public interface ILogicBase<TDto, TEntity> : IDisposable where TDto : class, new() where TEntity : class, new()
    {
        IRepository<TEntity> Repository { get; set; }

        Task<CreateResponse<TDto>> CreateAsync(CreateRequest<TDto> request);
        Task<DeleteResponse<TDto>> DeleteAsync(DeleteRequest<TDto> request);
        Task<UpdateResponse<TDto>> UpdateAsync(UpdateRequest<TDto> request);
        Task<GetAllResponse<TDto>> GetAllAsync(GetAllRequest<TDto> request);
        Task<GetByIdResponse<TDto>> GetByIdAsync(GetByIdRequest<TDto> request);
        Task<SearchFirstResponse<TDto>> SearchFirstAsync(SearchFirstRequest<TEntity> request);
        //Task<SearchForResponse<TDto>> SearchForAsync(SearchForRequest<TEntity> request);

        TEntity MapToModel(TDto dto);
        TDto MapToDto(TEntity model);
    }
}
