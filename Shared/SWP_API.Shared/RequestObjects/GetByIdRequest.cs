using System.Runtime.Serialization;
using SWP_API.Shared.BaseClasses;

namespace SWP_API.Shared.RequestObjects
{
    [DataContract]
    public class GetByIdRequest<TDto> : RequestBase where TDto : class, new()
    {
        [DataMember]
        public object Key { get; set; }
        [DataMember]
        public RequestBase RequestBase { get; set; }


        public GetByIdRequest(object key)
        {
            Key = key;
            RequestBase = base.GetBase();
        }
    }
}
