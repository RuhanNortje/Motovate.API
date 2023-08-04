using SWP_API.MuleSoft.APIClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.MuleSoft.RequestObjects
{
    public class UpdateLeadRequest : BaseRequest
    {
        [DataMember]
        public UpdateLead updateLead { get; set; }
       
    }
}
