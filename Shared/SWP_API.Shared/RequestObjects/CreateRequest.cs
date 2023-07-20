using System.Runtime.Serialization;
using SWP_API.Shared.BaseClasses;

namespace SWP_API.Shared.RequestObjects
{
    [DataContract]
    public class CreateRequest<TDto> : RequestBase where TDto : class, new()
    {
        [DataMember]
        public TDto Item { get; set; }
        
        [DataMember]
        public RequestBase RequestBase { get; set; }

        public CreateRequest(TDto item)
        {
            Item = item;
            RequestBase = base.GetBase();
        }
        
    }
}
