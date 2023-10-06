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
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using static SWP_API.Models.LeadsDto;

namespace SWP_API.Controllers
{
    public class BookingController : ApiController
    {

        [ResponseType(typeof(BookingResponse))]
        [HttpPost]
        public async Task<IHttpActionResult> MakeBooking([FromBody] BookingCreateRequest bookingCreateRequest)
        {
            try
            {

                BookingResponse response = new BookingResponse();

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

                var log = await SharedMethods.DoAPILog(new SWP_API_LogDto()
                {
                    Controller_Name = "Bookings",
                    Controller_Function = "MakeBooking",
                    FullRequest = requestString,
                });

                if (log?.ID > 0)
                {

                    //moving code from BL to controller, was doing it in BL to keep it clean but it was causing issues with the API

                    using (var vehicleLogic = new VB_VEHICLESLogic())
                    using (var vehicleModelLogic = new VB_VEHICLE_MODEL_MMLogic())
                    using (var bookinglogic = new VB_BookingLogic())
                    using (var tasklogic = new TaskLogic())
                    using (var contactlogiic = new ContactLogic())
                    {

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

                        var vehiclemodel = await vehicleModelLogic.GetVehicleModelByID(vehicle.MODEL_ID);

                        //need clarification on this, if vehicle model is null, should we still create the booking?
                        if (vehiclemodel == null)
                        {
                            log.FullResponse = $@"No vehicle found:{bookingCreateRequest.VehicleID}";
                            log = await SharedMethods.DoAPILog(log);
                            return BadRequest($@"No vehicle found.");

                        };

                        //check if contact exists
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
                        };
                        var task = await tasklogic.CreateTask(taskRequest);

                        if (task == null)
                        {
                            log.FullResponse = $@"Task could not be created";
                            log = await SharedMethods.DoAPILog(log);
                            return BadRequest($@"Error creating task.");
                        }

                        bookingCreateRequest.taskid = task.ID;
                        bookingCreateRequest.contactdto = contact;  
                        bookingCreateRequest.vehicleDetail = vehiclemodel;
                        bookingCreateRequest.vb_vehiclesdto = vehicle;

                        response = await bookinglogic.CreateBooking(bookingCreateRequest);

                        log.FullResponse = $@"Status:{response.Status}|Message:{response.Message}|SWP_Booking_ID:{response.Booking_ID}";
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