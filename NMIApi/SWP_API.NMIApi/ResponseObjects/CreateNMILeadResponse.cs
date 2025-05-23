using SWP_API.Shared.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.NMIApi.ResponseObjects
{
    [DataContract(Namespace = "SWP_API.NMIApi.ResponseObjects", Name = "CreateNMILeadResponse")]
    [KnownType("CreateNMILeadResponse")]
    public class CreateNMILeadResponse
    {
        [DataMember]
        public bool APICallSuccess {  get; set; }
        [DataMember]
        public bool success { get; set; }
        [DataMember]
        public string message { get; set; }
        [DataMember]
        public string data { get; set; }
        [DataMember]
        public string SuccessMessage { get; set; }
        [DataMember]
        public string FriendlyErrorMessage { get; set; }
        [DataMember]
        public int id_swpApi_Log { get; set; }
    }
}
