using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.Shared.BaseClasses;
using SWP_API.Shared.Enums;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
using SWP_API.Shared.RequestObjects;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.BL
{
    public class ContactLogic : LogicBase<ContactDto, CONTACT>
    {
        public async Task<bool> TransferContacts(int dealerId, string userIDFrom, string userIDTo,
            ContactDto contact)
        {
            try
            {

                using (var data = new SWPEntities())
                {

                    var updateResult = data.SP_DoContactTransfer(contact.CONTACT_NO, dealerId, userIDTo, userIDFrom, "MOTM API");

                    if (updateResult > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
            }
            catch (DbEntityValidationException dbx)
            {
                // Retrieve the error messages as a list of strings.
                var errorMessages = dbx.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => x.ErrorMessage);

                // Join the list to a single string.
                var fullErrorMessage = string.Join("; ", errorMessages);

                // Combine the original exception message with the new one.
                var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

                // Throw a new DbEntityValidationException with the improved exception message.
                throw new System.Exception(exceptionMessage);
            }
            catch (System.Exception ex)
            {
                ErrorHandler.LogException(ex);
                return false;
            }
        }

        public async Task<ContactDto> VerifyIfContactExist(ContactDto contactDto)
        {
            //ID only
            if (!contactDto.ID_NUMBER.IsNullOrWhitespace())
            {
                var result = await Repository.SearchFirstAsync(p => p.ID_NUMBER == contactDto.ID_NUMBER && p.DEALER_ID == contactDto.DEALER_ID && p.CONTACT_ACTIVE_YN == "Y");

                if (result != null)
                {
                    return MapToDto(result);
                }
            }

            //Mobile and Last Name
            if (!contactDto.MOBILE.IsNullOrWhitespace())
            {
                var result = await Repository.SearchFirstAsync(p => p.MOBILE == contactDto.MOBILE && p.DEALER_ID == contactDto.DEALER_ID && p.CONTACT_ACTIVE_YN == "Y" && string.Compare(p.LAST_NAME, contactDto.LAST_NAME, StringComparison.OrdinalIgnoreCase) == 0);
                if (result != null)
                {
                    return MapToDto(result);
                }

            }
            //Email and Last Name
            if (!contactDto.EMAIL.IsNullOrWhitespace())
            {
                var result = await Repository.SearchFirstAsync(p => string.Compare(p.EMAIL, contactDto.EMAIL, StringComparison.OrdinalIgnoreCase) == 0 && p.DEALER_ID == contactDto.DEALER_ID && p.CONTACT_ACTIVE_YN == "Y" && string.Compare(p.LAST_NAME, contactDto.LAST_NAME, StringComparison.OrdinalIgnoreCase) == 0);
                if (result != null)
                {
                    return MapToDto(result);
                }
            }

            return null;
        }
        public async Task<ContactDto> GetByHashDashIDandDealerID(string HashDashContactID, int DealerID)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    var user = await data.CONTACTS.FirstOrDefaultAsync(x => x.DEALER_ID == DealerID && x.HD_ID == HashDashContactID);
                    return user != null ? MapToDto(user) : null;

                }
            }
            catch (DbEntityValidationException dbx)
            {
                var ErrorMessage = dbx.EntityValidationErrors
                                   .SelectMany(x => x.ValidationErrors)
                                   .Select(x => x.ErrorMessage);

                var fullErrorMessage = string.Join(";", ErrorMessage);

                var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

                throw new Exception(exceptionMessage);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return null;
            }


        }
        public async Task<ContactResponse> CheckIfContactExistsWithIDLastNameEmailMobile(BookingCreateRequest createRequest)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    var existingcontact = MapToDto(await data.CONTACTS.FirstOrDefaultAsync(x => x.DEALER_ID == createRequest.DealerID && x.FIRST_NAME == createRequest.FirstName &&
                    x.LAST_NAME == createRequest.LastName && x.EMAIL == createRequest.EmailAddress && x.MOBILE == createRequest.PhoneNumber));


                    if (existingcontact == null)
                    {
                        ContactRequest contactRequest = new ContactRequest();
                        contactRequest.DealerID = createRequest.DealerID;
                        contactRequest.FirstName = createRequest.FirstName;
                        contactRequest.LastName = createRequest.LastName;
                        contactRequest.EmailAddress = createRequest.EmailAddress;
                        contactRequest.PhoneNumber = createRequest.PhoneNumber;
                        contactRequest.Title = createRequest.Title;
                        contactRequest.user_id = createRequest.userid;
                        contactRequest.iduser = createRequest.iduser;


                        var contact = await CreateContact(contactRequest);
                        existingcontact = contact;

                    }

                    if (existingcontact?.ID > 0)
                    {
                        return new ContactResponse() { Status = "Success", Message = "Contact created.", Contact_ID = existingcontact.ID };
                    }
                    else
                    {
                        return new ContactResponse() { Status = "Failed", Message = "Failed to create contact.", Contact_ID = 0 };
                    }

                }
            }
            catch (DbEntityValidationException dbx)
            {
                var ErrorMessage = dbx.EntityValidationErrors
                                   .SelectMany(x => x.ValidationErrors)
                                   .Select(x => x.ErrorMessage);

                var fullErrorMessage = string.Join(";", ErrorMessage);

                var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

                throw new Exception(exceptionMessage);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return new ContactResponse() { Status = "Failed", Message = "Failed to create contact.", Contact_ID = 0 };
            }
        }

        public async Task<ContactDto> CreateContact(ContactRequest createRequest)
        {

            try
            {
                using (var lookuplogic = new LookupLogic())
                using (var registerLogic = new RegisterLogic())
                using (var userLogic = new UserLogic())
                using (var contactuserLogic = new ContactUserLogic())
                using (var data = new SWPEntities())
                {
                    var preferlang = await lookuplogic.GetAllByDealerIdAndCategory(0, "Languages", false);                     

                    var contact = new CONTACT();
                    contact.DEALER_ID = createRequest.DealerID;
                    contact.FIRST_NAME = createRequest.FirstName;
                    contact.LAST_NAME = createRequest.LastName;
                    contact.EMAIL = createRequest.EmailAddress;
                    contact.MOBILE = createRequest.PhoneNumber;
                    contact.DEACTIVATED = "N";
                    contact.CREATED_BY = createRequest.user_id; 
                    contact.CONTACT_NO = (await registerLogic.GetNextRegisterNumberByDealerIdAndFlag(createRequest.DealerID, "C", null)).NEXT_NUMBER; 
                    contact.General_Info_Communication = "N";
                    contact.Promotional_Info_Communication = "N";
                    contact.PREF_LANGUAGE_ID = preferlang.Where(x => x.CODE == "ENG").FirstOrDefault().ID;
                    contact.DATE_CREATED = DateTime.Now;
                    contact.MODIFIED_BY = createRequest.user_id;
                    contact.DATE_MODIFIED = DateTime.Now;
                    contact.CONTACT_ACTIVE_YN = "Y";

                    data.CONTACTS.Add(contact);
                    data.SaveChanges();

                    if (contact?.ID > 0) //create contact user
                    {
                        ContactUserDto contactUserDto = new ContactUserDto();
                        contactUserDto.IdContact = contact.ID;
                        contactUserDto.IdUser = createRequest.iduser;
                        contactUserDto.DEALER_ID = createRequest.DealerID;
                        contactUserDto.USER_ID = createRequest.user_id;
                        contactUserDto.CONTACT_NO = (int)contact.CONTACT_NO;
                         
                        var contactUto = (await contactuserLogic.CreateAsync(new Shared.RequestObjects.CreateRequest<ContactUserDto>(contactUserDto))).Item;
                    } 

                    return contact != null ? MapToDto(contact) : null;
                }
            }
            catch (DbEntityValidationException dbx)
            {
                var ErrorMessage = dbx.EntityValidationErrors
                                   .SelectMany(x => x.ValidationErrors)
                                   .Select(x => x.ErrorMessage);

                var fullErrorMessage = string.Join(";", ErrorMessage);

                var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

                throw new Exception(exceptionMessage);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return null;
            }

        }

        public async Task<ContactDto> GetContactByID(int contactID)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var contact = data.CONTACTS.FirstOrDefault(x => x.ID == contactID);
                    return contact != null ? MapToDto(contact) : null;
                }


            }
            catch (DbEntityValidationException dbx)
            {
                var ErrorMessage = dbx.EntityValidationErrors
                                   .SelectMany(x => x.ValidationErrors)
                                   .Select(x => x.ErrorMessage);

                var fullErrorMessage = string.Join(";", ErrorMessage);

                var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

                throw new Exception(exceptionMessage);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return null;
            }

        }
    }
}
