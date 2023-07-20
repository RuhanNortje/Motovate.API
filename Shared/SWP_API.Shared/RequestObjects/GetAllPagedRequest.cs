using System.Runtime.Serialization;
using SWP_API.Shared.BaseClasses;

namespace SWP_API.Shared.RequestObjects
{
    [DataContract]
    public class GetAllPagedRequest<TDto> : RequestBase where TDto : class, new()
    {
        [DataMember] public int PageSize { get; set; }
        [DataMember] public int CurrentPageIndex { get; set; }
        [DataMember] public int TotalRecords { get; }
        [DataMember] public RequestBase RequestBase { get; set; }

        public GetAllPagedRequest(int pageSize, int currentPageIndex, ref int totalRecords)
        {
            TotalRecords = totalRecords;
            PageSize = pageSize;
            CurrentPageIndex = currentPageIndex;
            RequestBase = base.GetBase();
        }

        
    }
}
