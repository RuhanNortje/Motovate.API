using System.Net;
using System.Runtime.Serialization;

namespace SWP_API.Shared.BaseClasses
{
    [DataContract(Namespace = "SWP_API.Shared.BaseClasses", Name = "ResponseBase")]
    [KnownType(typeof(ResponseBase))]
    public class ResponseBase
    {
        [DataMember]
        public bool IsSuccess { get; set; }
        [DataMember]
        public bool IsWebCallSuccess { get; set; }

        [DataMember]
        public string SuccessMessage { get; set; }

        [DataMember]
        public bool success { get; set; }

        [DataMember]
        public int? LocalErrorCode { get; set; }

        [DataMember]
        public string FriendlyErrorMessage { get; set; }
        [DataMember]
        public HttpStatusCode HttpStatusCode { get; set; }

    }
}
