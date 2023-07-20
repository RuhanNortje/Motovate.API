using System.ServiceModel;
using SWP_API.Shared.RequestObjects;
using SWP_API.Shared.ResponseObjects;

namespace SWP_API.DAL.Interfaces
{
    [ServiceContract]
    public interface IBaseService<TDto, TEntity> where TDto : class, new() where TEntity : class, new()
    {
        ILogicBase<TDto,TEntity> LogicBase { get; set; }

        [OperationContract(Name = "Create")]
        CreateResponse<TDto> Create(CreateRequest<TDto> request);

        [OperationContract(Name = "Delete")]
        DeleteResponse<TDto> Delete(DeleteRequest<TDto> request);

        [OperationContract(Name = "Update")]
        UpdateResponse<TDto> Update(UpdateRequest<TDto> request);

        [OperationContract(Name = "GetAll")]
        GetAllResponse<TDto> GetAll(GetAllRequest<TDto> request);

        [OperationContract(Name = "GetById")]
        GetByIdResponse<TDto> GetById(GetByIdRequest<TDto> request);

        [OperationContract(Name = "SearchFirst")]
        SearchFirstResponse<TDto> SearchFirst(SearchFirstRequest<TEntity> request);

        [OperationContract(Name = "SearchFor")]
        SearchForResponse<TDto> SearchFor(SearchForRequest<TEntity> request);

        [OperationContract(Name = "GetAllPaged")]
        GetAllPagedResponse<TDto> GetAllPaged(GetAllPagedRequest<TDto> request);

        [OperationContract(Name = "GetAllConditional")]
        GetAllPagedAndFilteredResponse<TDto> GetAllPagedAndFiltered(GetAllPagedAndFilteredRequest<TDto> request);
    }
}
