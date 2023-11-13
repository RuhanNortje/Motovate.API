using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.HashDashApi.ApiClasses.RequestObjects
{
    [DataContract]
    public class HashDashSubmission
    {
        [DataMember]
        public string Dealership { get; set; }
        [DataMember]
        public string DealerCode { get; set; }
        [DataMember]
        public string SalesExec { get; set; }
        [DataMember]
        public string SalesExecID { get; set; }
        [DataMember]
        public string Customer { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string Mobile { get; set; }
        [DataMember]
        public object IDNumber { get; set; }
        [DataMember]
        public int QuoteNo { get; set; }
        [DataMember]
        public string Model { get; set; }
        [DataMember]
        public string VIN { get; set; }
        [DataMember]
        public string Status { get; set; }
        [DataMember]
        public int Age { get; set; }
        public DateTime QuoteCreated { get; set; }
        [DataMember]
        public DateTime LastUpdate { get; set; }
        [DataMember]
        public decimal TotalCost { get; set; }
        [DataMember]
        public byte[] PhysicalDocument { get; set; }
        [DataMember] 
        public string ReferralLink { get; set; }


    }
}
