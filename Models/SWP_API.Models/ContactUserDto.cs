using SWP_API.DAL;
using System;
using System.Linq.Expressions;
using System.Runtime.Serialization;

namespace SWP_API.Models
{
    [Serializable]
    [DataContract(Namespace = "SWP_API.Models", Name = "ContactUserDto")]
    [KnownType(typeof(ContactUserDto))]
    public class ContactUserDto
    {
        ////BCC/ BEGIN CUSTOM CODE SECTION 
        ////ECC/ END CUSTOM CODE SECTION 
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public int DEALER_ID { get; set; }
        [DataMember]
        public int CONTACT_NO { get; set; }
        [DataMember]
        public string USER_ID { get; set; }
        [DataMember]
        public Nullable<int> IdUser { get; set; }
        [DataMember]
        public Nullable<int> IdContact { get; set; }
    }

    public class ContactUserDtoMapper 
    {

        ////BCC/ BEGIN CUSTOM CODE SECTION 
        public CONTACT_USERS MapToModel(ContactUserDto dto)
        {
            return new CONTACT_USERS
            {
                ID = dto.ID,
                DEALER_ID = dto.DEALER_ID,
                CONTACT_NO = dto.CONTACT_NO,
                USER_ID = dto.USER_ID,
                IdUser = dto.IdUser,
                IdContact = dto.IdContact
            };
        }

        public ContactUserDto MapToDto(CONTACT_USERS model)
        {
            return new ContactUserDto
            {
                ID = model.ID,
                DEALER_ID = model.DEALER_ID,
                CONTACT_NO = model.CONTACT_NO,
                USER_ID = model.USER_ID,
                IdUser = model.IdUser,
                IdContact = model.IdContact
            };
        }

    }
}
