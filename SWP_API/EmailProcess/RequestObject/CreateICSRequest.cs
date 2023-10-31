using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SWP_API.EmailProcess.RequestObject
{
    public class CreateICSRequest
    {
        public string PreferredFileName { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string Location { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string FilePath { get; set; }
    }
}