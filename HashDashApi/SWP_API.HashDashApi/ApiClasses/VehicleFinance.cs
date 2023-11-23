using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.HashDashApi.ApiClasses
{
    public class VehicleFinance
    {
        [DataMember]
        public string Method { get; set; }
        [DataMember]
        public int Period { get; set; }
        [DataMember]
        public string FinancedBy { get; set; }
        [DataMember]
        public string BankName { get; set; }
        [DataMember]
        public string BranchCode { get; set; }
    }
}
