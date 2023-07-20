using System.Runtime.Serialization;
using SWP_API.Shared.BaseClasses;

namespace SWP_API.Shared.RequestObjects
{
    [DataContract]
    public class UpdateRequest<TDto> : RequestBase where TDto : class, new()
    {
        [DataMember]
        public object Key { get; set; }
        [DataMember]
        public TDto Item { get; set; }
        [DataMember]
        public RequestBase RequestBase { get; set; }

        public UpdateRequest(object key, TDto item)
        {
            Key = key;
            Item = item;
            RequestBase = base.GetBase();
        }

    }
}
