using System.Runtime.Serialization;
using SWP_API.Shared.BaseClasses;

namespace SWP_API.Shared.RequestObjects
{
    [DataContract]
    public class DeleteRequest<TDto> : RequestBase where TDto : new()
    {
        [DataMember]
        public TDto Item { get; set; }
        [DataMember]
        public RequestBase RequestBase { get; set; }

        public DeleteRequest(TDto item)
        {
            Item = item;
            RequestBase = base.GetBase();
        }
        
    }
}
