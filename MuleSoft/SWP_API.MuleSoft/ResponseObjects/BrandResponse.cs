using SWP_API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.MuleSoft.ResponseObjects
{
    public class BrandResponse
    {
        public List<VehicleDetail> vehicleDetail { get; set; }

        public bool success { get; set; }
    }
}
