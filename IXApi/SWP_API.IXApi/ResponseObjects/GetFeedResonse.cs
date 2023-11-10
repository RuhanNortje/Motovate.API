using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using SWP_API.IXApi.APIClasses;

namespace SWP_API.IXApi.ResponseObjects
{
    [DataContract(Namespace = "MotovateOnTheMove.IXApi.ResponseObjects", Name = "GetFeedResonse")]
    [KnownType(typeof(GetFeedResonse))]
    
    public class GetFeedResonse 
    {
        [DataMember]
        public List<Vehicles> result { get; set; }
        [DataMember]
        public string IX_DealerID { get; set; }
        [DataMember]
        public bool IsSuccess { get; set; }
        [DataMember]
        public bool FriendlyErrorMessage { get; set; }
    }
}
