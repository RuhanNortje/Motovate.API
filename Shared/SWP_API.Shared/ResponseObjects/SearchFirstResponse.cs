using System.Runtime.Serialization;
using SWP_API.Shared.BaseClasses;

namespace SWP_API.Shared.ResponseObjects
{
    [DataContract]
    public class SearchFirstResponse<TDto> : ResponseBase where TDto : class, new()
    {
        [DataMember] public TDto Item { get; set; }
    }
}
