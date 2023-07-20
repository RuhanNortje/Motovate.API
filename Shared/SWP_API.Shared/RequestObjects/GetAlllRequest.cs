using System.Runtime.Serialization;
using SWP_API.Shared.BaseClasses;

namespace SWP_API.Shared.RequestObjects
{
    [DataContract]
    public class GetAllRequest<TDto> : RequestBase where TDto : class, new()
    {
        [DataMember]
        public RequestBase RequestBase { get; set; }

        public GetAllRequest()
        {
            RequestBase = base.GetBase();
        }

    }
}
