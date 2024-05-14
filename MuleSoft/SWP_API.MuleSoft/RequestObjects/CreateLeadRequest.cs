using SWP_API.MuleSoft.APIClasses;
using SWP_API.Shared.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.MuleSoft.RequestObjects
{
    public class CreateLeadRequest : BaseRequest
    {
        public enum SalesForceLeadTtle
        {
            [Description("DR")]
            DR,
            [Description("PROF")]
            PROF,
            [Description("HON")]
            HON,
            [Description("MS")]
            MS,
            [Description("MISS")]
            MISS,
            [Description("MEV.")]
            MEV,
            [Description("MEJ.")]
            MEJ,
            [Description("MR")]
            MR,
            [Description("MNR.")]
            MNR,
            [Description("MRS")]
            MRS,
            [Description("REV")]
            REV,
            [Description("ME.")]
            ME
        }
        [DataMember]
        public Lead createLead { get; set; }

           

    }
}
