using SWP_API.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.Models
{
    public class VB_VEHICLESPDto
    {
        public int ID { get; set; }
        public string MODEL_DESC { get; set; }
        public int COLOUR_ID { get; set; }
        public string COLOUR { get; set; }
        public int TRIM_ID { get; set; }
        public string TRIM { get; set; }
        public string VIN_NR { get; set; }
        public string ENGINE_NR { get; set; }
        public string REG_NR { get; set; }
        public string TRANSMISSION { get; set; }
        public string STATUS { get; set; }
        public DateTime DATE_ADDED { get; set; }
        public int CURRENT_ODOMETER_READING { get; set; }
        public string DEMO { get; set; }
        public string MM_CODE { get; set; }
        public string MM_ONLY { get; set; }

        public string FULL_REG_DESC { get; set; }

        public string MAKE { get; set; }
        public string Comments { get; set; }
        public DateTime? ExpectedBackDate { get; set; }
        public int DEALER_ID { get; set; }
        public int GROUP_DEALER_ID { get; set; }
        public string DEALER_NAME { get; set; }
        public Nullable<decimal> RATE { get; set; }

    }

    public class VB_VEHICLESPDtoMapper
    {
        public VB_VEHICLESPDto MapToDto(SP_GETVBVehicles_Result mod)
        {
            return new VB_VEHICLESPDto
            {
                ID = mod.ID,
                MODEL_DESC = mod.MODEL_DESC,
                COLOUR_ID = mod.COLOUR_ID,
                COLOUR = mod.COLOUR,
                TRIM_ID = mod.TRIM_ID,
                TRIM = mod.TRIM,
                VIN_NR = mod.VIN_NR,
                ENGINE_NR = mod.ENGINE_NR,
                REG_NR = mod.REG_NR,
                TRANSMISSION = mod.TRANSMISSION,
                STATUS = mod.STATUS,
                DATE_ADDED = mod.DATE_ADDED,
                CURRENT_ODOMETER_READING = mod.CURRENT_ODOMETER_READING,
                DEMO = mod.DEMO,
                MM_CODE = mod.MM_CODE,
                MM_ONLY = mod.MM_ONLY,
                FULL_REG_DESC = mod.FULL_REG_DESC,
                MAKE = mod.MAKE,
                Comments = mod.Comments,
                ExpectedBackDate = mod.ExpectedBackDate,
                DEALER_ID = mod.DEALER_ID,
                GROUP_DEALER_ID = mod.GROUP_DEALER_ID,
                DEALER_NAME = mod.DEALER_NAME,
                RATE = mod.RATE
            };
        }

    }
}
