using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SWP_API.Models
{
    public class RefreshTokenModel
    {
        public string Token { get; set; }
        public string UserId { get; set; }
        public DateTime ExpirationDate { get; set; }
    }
}