using Newtonsoft.Json;
using SWP_API.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.Models
{

    [DataContract(Namespace = "SWP_API.Models", Name = "VB_BOOKINGSDto")]

    [KnownType(typeof(VB_BOOKINGSDto))]

    public class VB_BOOKINGSDto
    {
        [DataMember] public int ID { get; set; }
        [DataMember] public int? VB_VEHICLE_ID { get; set; }
        [DataMember] public int DEALER_ID { get; set; }
        [DataMember] public string USER_ID { get; set; }
        [DataMember] public int CONTACT_NO { get; set; }
        [DataMember] public string CONTACT { get; set; }
        [DataMember] public string CONTACT_PHONE { get; set; }
        [DataMember] public DateTime START_DATE { get; set; }
        [DataMember] public DateTime END_DATE { get; set; }
        [DataMember] public string VENUE { get; set; }
        [DataMember] public string REASON { get; set; }
        [DataMember] public string GATE_PASS { get; set; }
        [DataMember] public string NOTES { get; set; }
        [DataMember] public string STATUS { get; set; }
        [DataMember] public string COMPLETED_YN { get; set; }
        [DataMember] public string BOOKING_STATUS { get; set; }
        [DataMember] public string COMMENT { get; set; }
        [DataMember] public int? ODOMETER_READING { get; set; }
        [DataMember] public DateTime? REMINDER_DATE { get; set; }
        [DataMember] public int? TASK_ID { get; set; }
        [DataMember] public int? LeadId { get; set; }
        [DataMember] public int? IdVbOdometerReading { get; set; }
        [DataMember] public int? IdContact { get; set; }
        [DataMember] public int? IdStock { get; set; }
        [DataMember] public int? IdUser { get; set; }
        [DataMember] public DateTime? ACTUAL_START { get; set; }
        [DataMember] public DateTime? ACTUAL_END { get; set; }
        [DataMember] public string IS_BackDated { get; set; }
        [DataMember] public bool? Needs_Auth { get; set; }
        [DataMember] public bool? Authenticated { get; set; }
        [DataMember] public byte[] License_upload { get; set; }
        [DataMember] public string Created_By { get; set; }

        //custom
        [DataMember] public string BRAND { get; set; }
        [DataMember] public string MODEL_DESC { get; set; }

        //end custom

    }

    public class BookingResponse
    {
        [DataMember]
        public string Message { get; set; }
        [DataMember]
        public int Booking_ID { get; set; }
        [DataMember]
        public string Status { get; set; }

        [DataMember]
        public bool emailSent { get; set; }
        [DataMember]
        public bool salesForceLeadCreated { get; set; }
        [DataMember]
        [JsonIgnore]
        public VB_BOOKINGSDto BOOKINGSDto { get; set; }
    }

    public class BookingCreateRequest
    {

        [DataMember]
        [JsonRequired]
        public int DealerID { get; set; }

        [DataMember]
        public string Title { get; set; }
        [DataMember]
        [JsonRequired]
        public string FirstName { get; set; }
        [DataMember]
        [JsonRequired]
        public string LastName { get; set; }
        [DataMember]
        [JsonRequired]
        public string EmailAddress { get; set; }
        [DataMember]
        [JsonRequired]
        public string PhoneNumber { get; set; }
        [DataMember]
        [JsonRequired]
        public int VehicleID { get; set; }
        [DataMember]
        [JsonRequired]
        public DateTime Begin { get; set; }
        [DataMember]
        [JsonRequired]
        public DateTime End { get; set; }
        [DataMember]
        [JsonRequired]
        public byte[] License_upload { get; set; }

        [DataMember]
        [JsonIgnore]
        public bool Require_Authenticate { get; set; }

        [DataMember]
        [JsonIgnore]
        public ContactDto contactdto { get; set; }

        [DataMember]
        [JsonIgnore]
        public VB_VEHICLE_MODEL_MMDto vehicleDetail { get; set; }

        [DataMember]
        [JsonIgnore]
        public VB_VEHICLESDto vb_vehiclesdto { get; set; }

        [DataMember]
        [JsonIgnore]
        public int taskid { get; set; }

        [DataMember]
        [JsonIgnore]
        public int leadid { get; set; }
        [DataMember]
        [JsonIgnore]
        public int iduser { get; set; }
        [DataMember]
        [JsonIgnore]
        public string userid { get; set; } 

    }

    public class AuthorizeBookingResponseList
    {
        [DataMember]
        public string Message { get; set; }
        [DataMember]
        public string Status { get; set; }
        [DataMember]
        public List<VB_BOOKINGSDto> BOOKINGS { get; set; }

    }

    public class RetrieveDealerAuthBookingRequest
    {
        [DataMember]
        public int dealerID { get; set; }    
        
    }

    public class AuthorizeBookingRequest
    {
        [DataMember]
        public int BookingID { get; set; }
    
    }

    public class AuthorizeBookingResponse
    { 
        public string Message { get; set; } 
        public string Status { get; set; }
    
    }

    public static class VB_BOOKINGSDtoMapper
    {

        public static VB_BOOKINGSDto MapToDto(VB_BOOKINGS p)
        {
            using (var dealerRepo = new Repository<VB_VEHICLES>())
            {

                return new VB_BOOKINGSDto
                {
                    ID = p.ID,
                    VB_VEHICLE_ID = p.VB_VEHICLE_ID,
                    DEALER_ID = p.DEALER_ID,
                    USER_ID = p.USER_ID,
                    CONTACT_NO = p.CONTACT_NO,
                    CONTACT = p.CONTACT,
                    CONTACT_PHONE = p.CONTACT_PHONE,
                    START_DATE = p.START_DATE,
                    END_DATE = p.END_DATE,
                    VENUE = p.VENUE,
                    REASON = p.REASON,
                    GATE_PASS = p.GATE_PASS,
                    NOTES = p.NOTES,
                    STATUS = p.STATUS,
                    COMPLETED_YN = p.COMPLETED_YN,
                    BOOKING_STATUS = p.BOOKING_STATUS,
                    COMMENT = p.COMMENT,
                    ODOMETER_READING = p.ODOMETER_READING,
                    REMINDER_DATE = p.REMINDER_DATE,
                    TASK_ID = p.TASK_ID,
                    LeadId = p.LeadId,
                    IdVbOdometerReading = p.IdVbOdometerReading,
                    IdContact = p.IdContact,
                    IdStock = p.IdStock,
                    IdUser = p.IdUser,
                    ACTUAL_START = p.ACTUAL_START,
                    ACTUAL_END = p.ACTUAL_END,
                    IS_BackDated = p.IS_BackDated,
                    Needs_Auth = p.Needs_Auth,
                    Authenticated = p.Authenticated,
                    License_upload = p.License_upload,
                    Created_By = p.Created_By
                };
            
            }


        }

        public static VB_BOOKINGS MapToModel(VB_BOOKINGSDto dto)
        { 
            return new VB_BOOKINGS
            {
                ID = dto.ID,
                VB_VEHICLE_ID = dto.VB_VEHICLE_ID,
                DEALER_ID = dto.DEALER_ID,
                USER_ID = dto.USER_ID,
                CONTACT_NO = dto.CONTACT_NO,
                CONTACT = dto.CONTACT,
                CONTACT_PHONE = dto.CONTACT_PHONE,
                START_DATE = dto.START_DATE,
                END_DATE = dto.END_DATE,
                VENUE = dto.VENUE,
                REASON = dto.REASON,
                GATE_PASS = dto.GATE_PASS,
                NOTES = dto.NOTES,
                STATUS = dto.STATUS,
                COMPLETED_YN = dto.COMPLETED_YN,
                BOOKING_STATUS = dto.BOOKING_STATUS,
                COMMENT = dto.COMMENT,
                ODOMETER_READING = dto.ODOMETER_READING,
                REMINDER_DATE = dto.REMINDER_DATE,
                TASK_ID = dto.TASK_ID,
                LeadId = dto.LeadId,
                IdVbOdometerReading = dto.IdVbOdometerReading,
                IdContact = dto.IdContact,
                IdStock = dto.IdStock,
                IdUser = dto.IdUser,
                ACTUAL_START = dto.ACTUAL_START,
                ACTUAL_END = dto.ACTUAL_END,
                IS_BackDated = dto.IS_BackDated,
                Needs_Auth = dto.Needs_Auth,
                Authenticated = dto.Authenticated,
                License_upload = dto.License_upload,
                Created_By = dto.Created_By
            };
        }

    }

}
