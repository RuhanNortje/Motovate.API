using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.HashDashApi.ApiClasses.RequestObjects
{
    public class HashDashSubmission
    {
        [DataMember]
        public int DealerID { get; set; }
        [DataMember]
        public string DealerCode { get; set; }
        [DataMember]
        public DateTime? DateCreated { get; set; } = DateTime.Now;
        [DataMember]
        public LeadInfo Lead { get; set; }
        [DataMember]
        public ClientInfo Client { get; set; }
        [DataMember]
        public LeadVehicle leadVehicle { get; set; }



        public class LeadInfo
        {
            public enum DepartmentCodes
            {
                UsedCar = 1,
                NewCar = 2,
                Service = 5,
                General = 6,
                Parts = 7,
                Unkown = 16
            }

            public int LeadDepartmentID { get; set; }
            public long? UserID { get; set; }
            public string ID { get; set; }
            public string Description { get; set; }
        }

        public class ClientInfo
        {
            public string ID { get; set; }
            public string ContactNumber { get; set; }
            public string Email { get; set; }
            public string FirstName { get; set; }
            public string Surname { get; set; }
            public string IDNumber { get; set; }
            public string HomeNumber { get; set; }
            public string WorkNumber { get; set; }
            public string Area { get; set; }
        }

        public class LeadVehicle
        {
            public string MMCode { get; set; }
            public string Make { get; set; }
            public string Model { get; set; }
            public string Variant { get; set; }
            public string Year { get; set; }
            public string Color { get; set; }
            public string Price { get; set; }
            public string Mileage { get; set; }
            public string VIN { get; set; }
            public string RegistrationNo { get; set; }
            public string Reference { get; set; }
        }


    }
}







