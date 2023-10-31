using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using SWP_API.DAL;

namespace SWP_API.Models
{

    [DataContract(Namespace = "SWP_API.Models", Name = "VB_VEHICLESDto")]

    [KnownType(typeof(DealerDto))]

    public class VB_VEHICLESDto
    {
        [DataMember] public int ID { get; set; }
        [DataMember] public int DEALER_ID { get; set; }
        [DataMember] public string USER_ID { get; set; }
        [DataMember] public int MODEL_ID { get; set; }
        [DataMember] public int COLOUR_ID { get; set; }
        [DataMember] public int TRIM_ID { get; set; }
        [DataMember] public string VIN_NR { get; set; }
        [DataMember] public string ENGINE_NR { get; set; }
        [DataMember] public string REG_NR { get; set; }
        [DataMember] public string TRANSMISSION { get; set; }
        [DataMember] public string STATUS { get; set; }
        [DataMember] public DateTime DATE_ADDED { get; set; }
        [DataMember] public int? CURRENT_ODOMETER_READING { get; set; }
        [DataMember] public string DEMO { get; set; }
        [DataMember] public string MM_CODE { get; set; }
        [DataMember] public string MM_ONLY { get; set; }
        [DataMember] public string Comments { get; set; }
        [DataMember] public int? GROUP_DEALER_ID { get; set; }
        [DataMember] public bool? CAN_TRANSFER { get; set; }
        [DataMember] public string IS_BILLABLE { get; set; }
        [DataMember] public Nullable<decimal> RATE { get; set; }

    }

    public class DealerBrandModelsResponse
    {
        public List<Dealerbandmodel> DealerBrandModel { get; set; }
        public bool success { get; set; }

        public string message { get; set; }


    }

    public static class VB_VEHICLESDtoMapper
    {
        public static VB_VEHICLESDto MapToDto(VB_VEHICLES mod)
        {
            using (var dealerRepo = new Repository<VB_VEHICLES>())
            {

                return new VB_VEHICLESDto
                {
                    ID = mod.ID,
                    DEALER_ID = mod.DEALER_ID,
                    USER_ID = mod.USER_ID,
                    MODEL_ID = mod.MODEL_ID,
                    COLOUR_ID = mod.COLOUR_ID,
                    TRIM_ID = mod.TRIM_ID,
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
                    Comments = mod.Comments,
                    GROUP_DEALER_ID = mod.GROUP_DEALER_ID,
                    CAN_TRANSFER = mod.CAN_TRANSFER,
                    IS_BILLABLE = mod.IS_BILLABLE,
                    RATE = mod.RATE
                };

            }

        }
        public static VB_VEHICLES MapToModel(VB_VEHICLESDto dto)
        {
            return new VB_VEHICLES
            {
                ID = dto.ID,
                DEALER_ID = dto.DEALER_ID,
                USER_ID = dto.USER_ID,
                MODEL_ID = dto.MODEL_ID,
                COLOUR_ID = dto.COLOUR_ID,
                TRIM_ID = dto.TRIM_ID,
                VIN_NR = dto.VIN_NR,
                ENGINE_NR = dto.ENGINE_NR,
                REG_NR = dto.REG_NR,
                TRANSMISSION = dto.TRANSMISSION,
                STATUS = dto.STATUS,
                DATE_ADDED = dto.DATE_ADDED,
                CURRENT_ODOMETER_READING = dto.CURRENT_ODOMETER_READING,
                DEMO = dto.DEMO,
                MM_CODE = dto.MM_CODE,
                MM_ONLY = dto.MM_ONLY,
                Comments = dto.Comments,
                GROUP_DEALER_ID = dto.GROUP_DEALER_ID,
                CAN_TRANSFER = dto.CAN_TRANSFER,
                IS_BILLABLE = dto.IS_BILLABLE,
                RATE = dto.RATE
            };
         
        }
    }
}
