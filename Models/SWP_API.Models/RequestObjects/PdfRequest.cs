using SWP_API.Shared.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace SWP_API.Models.RequestObjects
{
    public class PdfRequest
    {

       [DataMember]
       public QuoteDto quoteDto { get; set; }
        [DataMember]
        public XmlDocument xmlForDocument { get; set; }

        [DataMember]
        public int DocumentTypeId { get; set; }

        [DataMember]
        public string DocumentTypeShortDescription { get; set; }

        [DataMember]
        public string XslName { get; set; }

        [DataMember]
        public bool HideFields { get; set; }
        [DataMember]
        public int DealerID { get; set; }
        [DataMember]
        public string DealDocumentationPath { get; set; }
    }
    public class HTMLRequest
    {
        [DataMember]
        public VB_BOOKINGSDto bookingDto { get; set; }
        [DataMember]
        public DealerDto DealerDto { get; set; }
        [DataMember]
        public string DealDocumentationPath { get; set; }
    }
}
