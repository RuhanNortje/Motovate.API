using Newtonsoft.Json;
using SWP_API.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
namespace SWP_API.Models
{

    [DataContract(Namespace = "SWP_API.Models", Name = "VB_VEHICLE_MODEL_MMDto")]

    [KnownType(typeof(VB_VEHICLE_MODEL_MMDto))]

    public class VB_VEHICLE_MODEL_MMDto
    {
        [DataMember] public int ID { get; set; }
        [DataMember] public string MM_Code { get; set; }
        [DataMember] public string BRAND { get; set; }
        [DataMember] public string MODEL_DESC { get; set; }
        [DataMember] public string MODEL_CODE { get; set; }
        [DataMember] public string SERIES_DESC { get; set; }
    }

    public class BrandRequest
    {
        public string brandname { get; set; }

        public int? dealerID { get; set; }
    }

    public class DealerVehicleRequest
    {
        public int dealerID { get; set; }
        public DateTime dateselect { get; set; }

    }

    

    public class VehicleResponse
    {
        public List<VehicleDetail> vehicleDetail { get; set; }

        public bool success { get; set; }
        public string message { get; set; }
    }

    public class AvailableVehicleResponse
    {
        public List<VB_VEHICLESPDto> availableVehicles { get; set; }

        public bool success { get; set; }
    }


    public class VehicleTimeResponse
    {
        [JsonProperty("Vehicle")]

        public VehicleDetail Vehicle { get; set; }

        [JsonProperty("Timeslots")]

        public List<TimePeriod_string> Timeslots { get; set; }


        [JsonProperty("message")]

        public string message { get; set; }

        [JsonProperty("success")]
        public bool success { get; set; }


    }

    public class VehicleTimeRequest
    {
        public int vehicleID { get; set; }
        public DateTime selectDate { get; set; }
    }

    public static class VB_VEHICLE_MODEL_MMDtoMapper
    {

        public static VB_VEHICLE_MODEL_MMDto MapToDto(VB_VEHICLE_MODEL_MM p)
        {
            using (var dealerRepo = new Repository<VB_VEHICLE_MODEL_MM>())
            {
            
                return new VB_VEHICLE_MODEL_MMDto
                {
                    ID = p.ID,
                    MM_Code = p.MM_Code,
                    BRAND = p.BRAND,
                    MODEL_DESC = p.MODEL_DESC,
                    MODEL_CODE = p.MODEL_CODE,
                    SERIES_DESC = p.SERIES_DESC,
                };
            }
        }

        public static VB_VEHICLE_MODEL_MM MapFromDto(VB_VEHICLE_MODEL_MMDto p)
        {
            using (var dealerRepo = new Repository<VB_VEHICLE_MODEL_MM>())
            {
            
                return new VB_VEHICLE_MODEL_MM
                {
                    ID = p.ID,
                    MM_Code = p.MM_Code,
                    BRAND = p.BRAND,
                    MODEL_DESC = p.MODEL_DESC,
                    MODEL_CODE = p.MODEL_CODE,
                    SERIES_DESC = p.SERIES_DESC,
                };
            }
        }
    }

}
