using Newtonsoft.Json;
using Swashbuckle.Swagger;
using SWP_API.BL;
using SWP_API.Methods;
using SWP_API.Models;
using SWP_API.MuleSoft;
using SWP_API.MuleSoft.RequestObjects;
using SWP_API.MuleSoft.ResponseObjects;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
using SWP_API.Shared.Utilities;
using System;
using SWP_API.EmailHub;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using SWP_API.DAL;
using SWP_API.EmailHub.ResponseObjects;
using SWP_API.EmailHub.RequestObject;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using SWP_API.Shared.Enums;
using SWP_API.Models.CustomeDto;

namespace SWP_API.Controllers
{
    [Authorize]
    [RoutePrefix("api/Booking")]
    public class BookingController : ApiController
    {

        private string NetworkLocation { get; } = ConfigurationManager.AppSettings["NetworkLocation"];
        string DealDocumentationDirectory = ConfigurationManager.AppSettings["DealDocumentationDirectory"];

        [ResponseType(typeof(BookingResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> MakeBooking([FromBody] BookingCreateRequest bookingCreateRequest)
        {
            try
            {

                BookingResponse response = new BookingResponse();

                //var userID_Default = ConfigurationManager.AppSettings["userID_Default"]; //mianly used for email username and password , can be used for other things like adding a user that created the booking
                //var dealerID_Default = ConfigurationManager.AppSettings["dealerID_Default"];  //used to get email settings from params  

                //if (userID_Default.IsNullOrWhitespace())
                //{
                //    return BadRequest("userID_Default not found in web.config");
                //}

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                string requestString = "";
                try
                {

                    string ErrorMessage = "";
                    if (JsonPropertyValidator<BookingCreateRequest>.ValidateObj(bookingCreateRequest, out ErrorMessage))
                    {
                        requestString = JsonConvert.SerializeObject(bookingCreateRequest);
                    }
                    else
                    {
                        return BadRequest($@"Json object validation failed. {ErrorMessage}");
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest($@"Unable to serialize json object. {ex.Message}");
                }

                #region(Controller Request Default)
                int IntegrationID = Request.Headers.GetValues("IntegrationID").FirstOrDefault().ToInt();

                SWP_API_LOGControllerCreateResponse logResponse = await SharedMethods.DoControllerCallAPILog("Booking", "MakeBooking", IntegrationID, bookingCreateRequest);

                if (!logResponse.IsSuccess)
                {
                    switch (logResponse.HttpStatusCode)
                    {
                        case HttpStatusCode.BadRequest:
                            return BadRequest(logResponse.FriendlyErrorMessage);
                        case HttpStatusCode.InternalServerError:
                            return InternalServerError();
                        default:
                            return InternalServerError();
                    }
                }

                var log = logResponse.log;
                #endregion

                if (log?.ID > 0)
                {
                    var integrationClient = AuthenticationLogic.GetIntegrationClient(IntegrationID);

                    //moving code from BL to controller, was doing it in BL to keep it clean but it was causing issues with the API

                    using (var vehicleLogic = new VB_VEHICLESLogic())
                    using (var vehicleModelLogic = new VB_VEHICLE_MODEL_MMLogic())
                    using (var bookinglogic = new VB_BookingLogic())
                    using (var paramAPIlogic = new ParamsAPILogic())
                    using (var tasklogic = new TaskLogic())
                    using (var userlogic = new UserLogic())
                    using (var dealerlogic = new DealerLogic())
                    using (var leadlogic = new LeadsLogic())
                    using (var notificationlogic = new NotificationMessageLogic())
                    using (var movementlogic = new VB_BOOKINGS_MOVEMENTLogic())
                    using (var securityroleLogic = new SECURITY_ROLELogic())
                    using (var contactlogiic = new ContactLogic())
                    {


                        var dealer = await dealerlogic.GetByDealerID(new DealerDto { DEALER_ID = bookingCreateRequest.DealerID });

                        if (dealer == null)
                        {
                            log.FullResponse = $@"Dealer not found:{bookingCreateRequest.DealerID}";
                            log = await SharedMethods.DoAPILog(log);
                            return BadRequest($@"Dealer not found.");
                        }

                        var user = await userlogic.GetByUserIDandDealerID("fduplessis", dealer.DEALER_ID);
                        if (user == null)
                        {
                            UserDto adminuser = new UserDto
                            {

                                DEALER_ID = dealer.DEALER_ID,
                                USER_ID = "fduplessis",
                                USER_NAME = "System",
                                LAST_NAME = "System",
                                FIRST_NAME = "System",
                                CELLPHONE = null,
                                TELH_NUMBER = null,
                                EMAIL_ADDRESS = null,
                                PASSWORD = "System",
                                TITLE = "Mr",
                                SALES_MANAGER_YN = "Y",
                                SALES_EXEC_YN = "Y",
                                MASTER_USER_YN = "Y",
                                DP_YN = "Y",
                                STOCK_CONTROLLER_YN = "Y",
                                REMINDERS_YN = "N",
                                DELETED_YN = "N",
                                ACTIVE_YN = "Y",
                                ROLE_CODE = "DEAPRI"
                            };

                            user = await userlogic.CreateUser(adminuser);
                        }

                        if (bookingCreateRequest.Title.Length == 0 || bookingCreateRequest.FirstName.Length == 0 || bookingCreateRequest.LastName.Length == 0 ||
                            bookingCreateRequest.EmailAddress.Length == 0)
                        {
                            response.Status = "Failed";
                            response.Message = "Title, First Name , Last Name and Email are required fields.";
                            return BadRequest(response.Message);
                        }

                        //first validate booking dates
                        response = await bookinglogic.ValidateBookingDates(bookingCreateRequest);

                        if (response.Status == "Failed")
                        {
                            log.FullResponse = $@"Invalide time selected:{bookingCreateRequest.VehicleID}";
                            log = await SharedMethods.DoAPILog(log);
                            return BadRequest(response.Message);
                        }

                        var vehicle = await vehicleLogic.GetVehicleByID(bookingCreateRequest.VehicleID);

                        if (vehicle == null)
                        {
                            log.FullResponse = $@"No vehicle found:{bookingCreateRequest.VehicleID}";
                            log = await SharedMethods.DoAPILog(log);
                            return BadRequest($@"No vehicle found.");

                        };

                        if (vehicle.DEALER_ID != dealer.DEALER_ID)
                        {
                            log.FullResponse = $@"Vehicle does not belong to dealer:{bookingCreateRequest.VehicleID}";
                            log = await SharedMethods.DoAPILog(log);
                            return BadRequest($@"Vehicle does not belong to dealer.");

                        }

                        var vehiclemodel = await vehicleModelLogic.GetVehicleModelByID(vehicle.MODEL_ID);

                        //need clarification on this, if vehicle model is null, should we still create the booking?
                        if (vehiclemodel == null)
                        {
                            log.FullResponse = $@"No vehicle found:{bookingCreateRequest.VehicleID}";
                            log = await SharedMethods.DoAPILog(log);
                            return BadRequest($@"No vehicle found.");

                        };

                        //check if lead exists , if not create new lead
                        #region lead
                        var sendLeadToSalesForce = (await paramAPIlogic.GetDealerParamsByCategoryCode(bookingCreateRequest.DealerID, "TestDrive", "Create_Lead_SalesForce", false))?.PARAM_VALUE == "Y" ? true : false;
                        if (!sendLeadToSalesForce)
                        {
                            TitleEnums titleEnum = (TitleEnums)Enum.Parse(typeof(TitleEnums), bookingCreateRequest.Title);
                            LeadsRequest leadsRequest = new LeadsRequest()
                            {
                                Brand = vehiclemodel.BRAND,
                                Model = vehiclemodel.MODEL_DESC,
                                EMAIL_ADDRESS = bookingCreateRequest.EmailAddress,
                                FIRST_NAME = bookingCreateRequest.FirstName,
                                LAST_NAME = bookingCreateRequest.LastName,
                                MobileNr = bookingCreateRequest.PhoneNumber,
                                TITLE = titleEnum,
                                SWP_DealerCode = dealer.DEALER_CODE,
                                Integration_Company = integrationClient.INTEGRATION_COMPANY,
                                LEAD_CategoryDescription = "SWP_API",
                                ID_Number = "",
                                Lead_Text = "New Contact Created",
                                Dealer_ID = dealer.DEALER_ID,
                                User_ID = user.USER_ID,
                                IdUser = user.ID,
                            };

                            var leadresponse = await leadlogic.CheckIfLeadExistsWithIDLastNameEmailMobile(leadsRequest);
                            bookingCreateRequest.leadid = leadresponse.SWP_Lead_ID;
                            if (leadresponse.Status == "Failed")
                            {
                                log.FullResponse = $@"Lead could not be created";
                                log = await SharedMethods.DoAPILog(log);
                                return BadRequest($@"Error creating lead.");
                            }
                        }



                        bookingCreateRequest.userid = user.USER_ID;
                        bookingCreateRequest.iduser = user.ID;

                        #endregion
                        //check if contact exists , if not create new contact
                        var contactresponse = await contactlogiic.CheckIfContactExistsWithIDLastNameEmailMobile(bookingCreateRequest);

                        // add if statment here tomorrow to check if contact exists, if not create new contact and add to booking
                        if (contactresponse.Status == "Failed")
                        {
                            log.FullResponse = $@"Contact could not be created";
                            log = await SharedMethods.DoAPILog(log);
                            return BadRequest($@"Error creating contact.");
                        }

                        var contact = await contactlogiic.GetContactByID(contactresponse.Contact_ID);

                        if (contact == null)
                        {
                            log.FullResponse = $@"Contact could not be found";
                            log = await SharedMethods.DoAPILog(log);
                            return BadRequest($@"Error fetching contact.");
                        }

                        //create task
                        TaskRequest taskRequest = new TaskRequest()
                        {
                            Contact_No = (int)contact.CONTACT_NO,
                            dealerId = bookingCreateRequest.DealerID,
                            endDate = bookingCreateRequest.End,
                            startdate = bookingCreateRequest.Begin,
                            idContact = contact.ID,
                            idUser_defualt = user.ID,
                        };
                        var task = await tasklogic.CreateTask(taskRequest);

                        if (task == null)
                        {
                            log.FullResponse = $@"Task could not be created";
                            log = await SharedMethods.DoAPILog(log);
                            return BadRequest($@"Error creating task.");
                        }

                        var authorize = await paramAPIlogic.GetDealerParamsByCategoryCode(bookingCreateRequest.DealerID, "AuthBooking", "Requires_Auth");

                        bookingCreateRequest.Require_Authenticate = authorize?.PARAM_VALUE == "Y" ? true : false;
                        bookingCreateRequest.taskid = task.ID;
                        bookingCreateRequest.contactdto = contact;
                        bookingCreateRequest.vehicleDetail = vehiclemodel;
                        bookingCreateRequest.vb_vehiclesdto = vehicle;

                        response = await bookinglogic.CreateBooking(bookingCreateRequest);
                        string SalesForceLeadCreateResponse = "NO INTEGRATED";
                        if (response.Status == "Failed")
                        {
                            log.FullResponse = $@"Booking could not be created";
                            log = await SharedMethods.DoAPILog(log);
                            return BadRequest($@"Error creating booking.");
                        }
                        else
                        {

                            #region create booking movement
                            var bookingmovement = new VB_BOOKINGS_MOVEMENTDto()
                            {
                                VB_BOOKING_ID = response.Booking_ID,
                                VB_VEHICLE_ID = bookingCreateRequest.VehicleID,
                                USER_ID = "fduplessis",
                                MOVEMENT_DATE = DateTime.Now,
                                STATUS = "Booking Created",
                            };

                            var movementUto = (await movementlogic.CreateAsync(new Shared.RequestObjects.CreateRequest<VB_BOOKINGS_MOVEMENTDto>(bookingmovement))).Item;

                            #endregion
                            #region (SalesForce Create Lead If Required)

                            if (sendLeadToSalesForce)
                            {
                                CreateLeadRequest sfLead = new CreateLeadRequest()
                                {
                                    DealerID = dealer.DEALER_ID,
                                    createLead = new MuleSoft.APIClasses.Lead()
                                    {
                                        firstName = bookingCreateRequest.FirstName,
                                        lastName = bookingCreateRequest.LastName,
                                        mobile = bookingCreateRequest.PhoneNumber,
                                        email = bookingCreateRequest.EmailAddress,
                                        brand = vehiclemodel.BRAND?.ToUpper(),
                                        academicTitle = contact.TITLE,
                                        informationComm = false,
                                        promotionalComm = false,
                                        vin = vehicle.VIN_NR,
                                        type = "B2C", //Business 2 Customer
                                        source = "TDR" ,// "Test Drive Request",
                                        phone = bookingCreateRequest.PhoneNumber,
                                        consentDate = DateTime.Now.ToString("yyyy-MM-dd"),
                                        vehicleCategory = "Stock Car",
                                        interest = new List<Dictionary<string, string>>()
                                        {
                                            new Dictionary<string, string>()
                                            {
                                                { "type", "Dealer Request" },
                                            }
                                        },
                                        interestCars = new List<MuleSoft.APIClasses.InterestCar>()
                                        {
                                           new MuleSoft.APIClasses.InterestCar()
                                           {
                                               modelCode = vehiclemodel.MODEL_CODE,
                                               carline = vehiclemodel.MODEL_DESC
                                           }
                                        },
                                        address = new MuleSoft.APIClasses.Address()
                                        {
                                            street = $@"{contact.STREET_ADDRESS_1} {contact.STREET_ADDRESS_2}",
                                            city = contact.CITY,
                                            postalCode = contact.STREET_CODE,
                                            country = contact.COUNTRY
                                        },
                                        notes = $@"Test Drive Booking for bookingID:{response.Booking_ID}",

                                    }
                                };

                                var sfResponse = await new MuleSoftSubmitter().CreateSalesForceLead(sfLead);
                                if (sfResponse.success)
                                {
                                    SalesForceLeadCreateResponse = "SUCCESS";
                                    response.salesForceLeadCreated = true;
                                }
                                else
                                {
                                    SalesForceLeadCreateResponse = "FAILED" + sfResponse.FriendlyErrorMessage;
                                    response.salesForceLeadCreated = false;
                                }

                            }
                            #endregion
                            #region send email 

                            EmailHub.EmailHub emailHub = new EmailHub.EmailHub();
                            EmailResponse emailResponse = new EmailResponse();


                            string emailBody = "";

                            if (bookingCreateRequest.Require_Authenticate) //email to send to customer and sales rep to confirm
                            {
                                #region email to send to customer
                                emailBody = $@"<p>Dear {bookingCreateRequest.Title} {bookingCreateRequest.FirstName} {bookingCreateRequest.LastName},</p>
                                                <p>Thank you for your booking request for vehicle : </p>
                                                <p>{vehiclemodel.BRAND} {vehiclemodel.MODEL_DESC}.</p> 
                                                <p> We will be in touch shortly to confirm your booking.</p>
                                                <p>Kind regards,</p>
                                                <p>{dealer.DEALER_NAME}</p>";

                                emailResponse = await emailHub.SendEmail(new EmailRequest
                                {

                                    Body = emailBody,
                                    ToRecipients = new List<string>() { contact.EMAIL },
                                    Subject = "Test drive booking confirmation",
                                    LocalIdUser = user.ID,
                                    LocalUsername = user.EMAIL_ADDRESS,
                                    LocalPassword = user.PASSWORD,
                                    HasAttachment = false,

                                    ShouldSend = true,
                                    LocalIdDealer = dealer.DEALER_ID,
                                    RequiresAPIBase = true,
                                    dealerID = bookingCreateRequest.DealerID
                                });
                                #endregion

                                //email to send to sales rep
                                #region email to send to sales rep
                                var confirmlinkParam = await paramAPIlogic.GetDealerParamsByCategoryCode(0, "System", "Approval_Link");

                                var confirmlink = confirmlinkParam?.PARAM_VALUE;

                                if (!confirmlink.IsNullOrWhitespace())
                                {
                                    confirmlink = confirmlink + $@"?bookingID={response.Booking_ID}&dealerID={bookingCreateRequest.DealerID}";
                                    var securitycode = await securityroleLogic.GetSecurityCode("Sales Executive");

                                    if (securitycode != null)
                                    {
                                        var dealerSalesRep = await userlogic.GetSalesRep(bookingCreateRequest.DealerID, securitycode);

                                        if (dealerSalesRep != null)
                                        {
                                            emailBody = $@"<p>Dear {dealerSalesRep.TITLE} {dealerSalesRep.FIRST_NAME} {dealerSalesRep.LAST_NAME},</p>
                                                <p>A booking has been made on {bookingCreateRequest.Begin.ToString("yyyy/MM/dd")} at {bookingCreateRequest.Begin.TimeOfDay}.</p> 
                                                <p>for vehicle : {vehiclemodel.BRAND} {vehiclemodel.MODEL_DESC}.</p>
                                                <p>Please click on the link below to approve booking.</p>
                                                <p><a href='{confirmlink}'>Confirm Booking</a></p>
                                                     <p>Kind regards,</p>
                                                <p>{dealer.DEALER_NAME}</p>";


                                            emailResponse = await emailHub.SendEmail(new EmailRequest
                                            {

                                                Body = emailBody,
                                                ToRecipients = new List<string>() { dealerSalesRep.EMAIL_ADDRESS },
                                                Subject = "Test drive booking confirmation",
                                                LocalIdUser = user.ID,
                                                LocalUsername = user.EMAIL_ADDRESS,
                                                LocalPassword = user.PASSWORD,
                                                HasAttachment = false,

                                                ShouldSend = true,
                                                LocalIdDealer = dealer.DEALER_ID,
                                                RequiresAPIBase = true,
                                                dealerID = bookingCreateRequest.DealerID
                                            });

                                            #region send notification


                                            NotificationMessageDto notification = new NotificationMessageDto();
                                            notification.TITLE = "Booking Approval";
                                            notification.BODY = $@"Hi {dealerSalesRep.FIRST_NAME} {dealerSalesRep.LAST_NAME}, New test drive has been booked <a href='{confirmlink}' class='btn btn-info'>Click here</a>";
                                            notification.DEALER_ID = bookingCreateRequest.DealerID;
                                            notification.USER_ID = dealerSalesRep.ID;
                                            notification.DATE_CREATED = DateTime.Now;
                                            notification.TYPE = "U";
                                            notification.READ_YN = "N";

                                            //notificationlogic
                                            var responseObj = (await notificationlogic.CreateAsync(new Shared.RequestObjects.CreateRequest<NotificationMessageDto>(notification))).Item;

                                            #endregion


                                        }

                                    }

                                }
                                #endregion
                            }
                            else
                            {

                                emailBody = $@"<p>Dear {bookingCreateRequest.Title} {bookingCreateRequest.FirstName} {bookingCreateRequest.LastName},</p>
                                                <p>A test drive booking has been scheduled for you on {bookingCreateRequest.Begin.ToString("yyyy/MM/dd")} at {bookingCreateRequest.Begin.TimeOfDay}. We are excited to offer</p>
                                                <p>you the opportunity to test drive the {vehiclemodel.BRAND} {vehiclemodel.MODEL_DESC}.</p>
                                                <p>Kindly note that you will be required to bring along your valid driver’s license.</p>
                                                <p>Should you have any queries, please do not hesitate to contact us.</p>
                                                <p>Kind regards,</p>
                                                <p>{dealer.DEALER_NAME}</p>
                                                <p>{dealer.TEL1_CODE} {dealer.TEL1_NUMBER}</p>";


                                //calendar invite
                                string calanderICSLocation = emailHub.GenerateICSInvitation(new EmailHub.RequestObject.CreateICSRequest()
                                {
                                    StartDateTime = bookingCreateRequest.Begin,
                                    EndDateTime = bookingCreateRequest.End,
                                    Subject = $@"Scheduled Test Drive Booking Invitation",
                                    Body = emailBody,
                                    Location = dealer.DEALER_NAME,
                                    From = user.EMAIL_ADDRESS,
                                    To = contact.EMAIL,
                                    PreferredFileName = $@"{response.Booking_ID}",
                                    FilePath = await GetTestDriveInvitePath()
                                });

                                response.BOOKINGSDto.BRAND = vehiclemodel.BRAND;
                                response.BOOKINGSDto.MODEL_DESC = vehiclemodel.MODEL_DESC;
                                var htmlBody = await bookinglogic.GenerateHTMLBody( new Models.RequestObjects.HTMLRequest() { 
                                    bookingDto = response.BOOKINGSDto, 
                                    DealerDto = dealer,
                                    DealDocumentationPath = DealDocumentationDirectory
                                });
                                emailResponse = await emailHub.SendEmail(new EmailRequest
                                {

                                    Body = htmlBody.HTMLBody,
                                    ToRecipients = new List<string>() { contact.EMAIL },
                                    Subject = "Confirmation of your Test Drive Booking",
                                    LocalIdUser = user.ID,
                                    Attachments = new List<string>() { calanderICSLocation },
                                    HasAttachment = true,
                                    ShouldSend = true,
                                    LocalUsername = user.EMAIL_ADDRESS,
                                    LocalPassword = user.PASSWORD,
                                    LocalIdDealer = dealer.DEALER_ID,
                                    RequiresAPIBase = true,
                                    dealerID = bookingCreateRequest.DealerID
                                });


                            }

                            response.emailSent = emailResponse.IsSuccess;
                            #endregion

                        }

                        log.FullResponse = $@"Status:{response.Status}|Message:{response.Message}|SWP_Booking_ID:{response.Booking_ID}|SF_CreateLead:{SalesForceLeadCreateResponse}";
                        log = await SharedMethods.DoAPILog(log);
                    }


                    return Ok(response);
                }
                else
                {
                    return InternalServerError();


                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return InternalServerError(ex);
            }
        }

        public async Task<string> GetTestDriveInvitePath()
        {
            return await Shared.Helpers.DirectoryHelper.CreateDirectoryAsync(System.IO.Path.Combine(NetworkLocation, "BookingInvitations"));
        }

        /*
        [ResponseType(typeof(BookingResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> MakeAuthBooking([FromBody] BookingCreateRequest bookingCreateRequest)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                bookingCreateRequest.needsAUTH = true;
                string requestString = "";
                try
                {

                    string ErrorMessage = "";
                    if (JsonPropertyValidator<BookingCreateRequest>.ValidateObj(bookingCreateRequest, out ErrorMessage))
                    {
                        requestString = JsonConvert.SerializeObject(bookingCreateRequest);
                    }
                    else
                    {
                        return BadRequest($@"Json object validation failed. {ErrorMessage}");
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest($@"Unable to serialize json object. {ex.Message}");
                }

                var log = await SharedMethods.DoAPILog(new SWP_API_LogDto()
                {
                    Controller_Name = "Bookings",
                    Controller_Function = "MakeAuthBooking",
                    FullRequest = requestString,
                });

                if (log?.ID > 0)
                {
                    VB_BookingLogic logic = new VB_BookingLogic();
                    BookingResponse response = await logic.CreateBooking(bookingCreateRequest);

                    log.FullResponse = $@"Status:{response.Status}|Message:{response.Message}|SWP_Booking_ID:{response.Booking_ID}";
                    log = await SharedMethods.DoAPILog(log);

                    return Ok(response);
                }
                else
                {
                    return InternalServerError();


                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return InternalServerError(ex);
            }
        } 

        [HttpGet]

        public async Task<IHttpActionResult> GetBookingsWaitingForAuth([FromBody] RetrieveDealerAuthBookingRequest authbookingRequest)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var log = await SharedMethods.DoAPILog(new SWP_API_LogDto()
                {
                    Controller_Name = "Bookings",
                    Controller_Function = "GetBookingsWaitingForAuth",
                    FullRequest = $@"dealerID:{authbookingRequest.dealerID}",
                });

                if (log?.ID > 0)
                {
                    VB_BookingLogic logic = new VB_BookingLogic();
                    AuthorizeBookingResponseList response = await logic.GetBookingsToAuthorize(authbookingRequest.dealerID);

                    log.FullResponse = $@"Status:{response.Status}|Message:{response.Message}|Dealer bookings waiting for authorization";
                    log = await SharedMethods.DoAPILog(log);

                    return Ok(response);
                }
                else
                {
                    return InternalServerError();   
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return InternalServerError(ex);
            }
        }

        [ResponseType(typeof(AuthorizeBookingResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> AuthorizeBooking([FromBody] AuthorizeBookingRequest authorizeBookingRequest)
        {

            AuthorizeBookingResponse authorizeBookingResponse = new AuthorizeBookingResponse();

            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                string requestString = "";
                try
                {

                    string ErrorMessage = "";
                    if (JsonPropertyValidator<AuthorizeBookingRequest>.ValidateObj(authorizeBookingRequest, out ErrorMessage))
                    {
                        requestString = JsonConvert.SerializeObject(authorizeBookingRequest);
                    }
                    else
                    {
                        return BadRequest($@"Json object validation failed. {ErrorMessage}");
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest($@"Unable to serialize json object. {ex.Message}");
                }

                var log = await SharedMethods.DoAPILog(new SWP_API_LogDto()
                {
                    Controller_Name = "Bookings",
                    Controller_Function = "MakeAuthBooking",
                    FullRequest = requestString,
                });

                if (log?.ID > 0)
                {
                    VB_BookingLogic logic = new VB_BookingLogic();
                    BookingResponse response = await logic.AuthorizeBooking(authorizeBookingRequest.BookingID);

                    log.FullResponse = $@"Status:{response.Status}|Message:{response.Message}|SWP_Booking_ID:{response.Booking_ID}";
                    log = await SharedMethods.DoAPILog(log);

                    return Ok(response);
                }
                else
                {
                    return InternalServerError();


                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return InternalServerError(ex);
            }
        }
        */
    }
}