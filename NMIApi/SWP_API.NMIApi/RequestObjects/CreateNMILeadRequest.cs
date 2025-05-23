using SWP_API.NMIApi.ApiClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.NMIApi.RequestObjects
{

    [DataContract(Namespace = "SWP_API.NMIApi.RequestObjects", Name = "CreateNMILeadRequest")]
    [KnownType(typeof(CreateNMILeadRequest))]

    public class CreateNMILeadRequest
    {

        [DataMember] public int DealerID { get; set; }
        [DataMember] public NMILead nmiLead { get; set; }



    }

}
