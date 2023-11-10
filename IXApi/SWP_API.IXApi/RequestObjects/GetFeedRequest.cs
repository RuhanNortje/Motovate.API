using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.IXApi.RequestObjects
{

    [DataContract(Namespace = "MotovateOnTheMove.IXApi.RequestObjects", Name = "GetFeedRequest")]
    [KnownType(typeof(GetFeedRequest))]

    public class GetFeedRequest
    {
        public enum FeedType
        {
            Active = 1,
            Excluded = 2,
            Invalid = 3,
            All = 4
        }
        [DataMember] public string URL { get; set; }
        [DataMember] public string IX_DealerID { get; set; }
        [DataMember] public string Username { get; set; }
        [DataMember] public string Password { get; set; }
        [DataMember] public FeedType feedType { get; set; }
        [DataMember] public int DealerID { get; set; }
        [DataMember] public string VehicleStockID { get; set; }
        [DataMember] public string StockNo { get; set; }


    }

}
