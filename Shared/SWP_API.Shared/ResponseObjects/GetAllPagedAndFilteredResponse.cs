using System.Collections.Generic;
using System.Runtime.Serialization;
using SWP_API.Shared.BaseClasses;

namespace SWP_API.Shared.ResponseObjects
{
    [DataContract]
    public class GetAllPagedAndFilteredResponse<TDto> :ResponseBase where TDto : class, new()
    {
        [DataMember] public List<TDto> ItemList { get; set; }
    }
}
