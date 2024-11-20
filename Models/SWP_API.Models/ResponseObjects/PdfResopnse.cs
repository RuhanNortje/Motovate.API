using SWP_API.Shared.BaseClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.Models.ResponseObjects
{
    public class PdfResopnse
    {

        [DataMember]
        public string Filename { get; set; }

        [DataMember]
        public int QuoteId { get; set; }

        [DataMember]
        public int DocumentTypeId { get; set; }

        [DataMember]
        public string DocumentTypeShortDescription { get; set; }
        [DataMember]
        public List<string> FileNames { get; set; }
        [DataMember]
        public string FriendlyErrorMessage { get; set; }
        [DataMember]
        public bool IsSuccess { get; set; }
        [DataMember]
        public byte[] PhysicalDocument { get; set; }
    }
    public class HTMLResponse 
    {
        [DataMember]
        public string Filename { get; set; }

        [DataMember]
        public string HTMLBody { get; set; }
        [DataMember]
        public bool IsSuccess{ get; set; }
    }
}
