using SWP_API.BL.Features;
using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.Models.RequestObjects;
using SWP_API.Models.ResponseObjects;
using SWP_API.Shared.Enums;
using SWP_API.Shared.Handlers;
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;


namespace SWP_API.BL
{
    public class VB_BookingLogic : LogicBase<VB_BOOKINGSDto, VB_BOOKINGS>
    {
        public async Task<HTMLResponse> GenerateHTMLBody(HTMLRequest request)
        {
            var response = new HTMLResponse
            {
                IsSuccess = false,
            };
            try
            {
                var html = new PdfGenerator();
                return await html.CreateHTMLDocumentAndReturnFileName(request);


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
                return response;
            }
        }
        public async Task<BookingResponse> CreateBooking(BookingCreateRequest bookingCreateRequest)
        {
            BookingResponse response = new BookingResponse() { Status = "Failed", Message = "Failed to create lead.", Booking_ID = 0 };

            try
            {

                using (var bookingLogic = new VB_BookingLogic())
                using (var paramAPIlogic = new ParamsAPILogic())
                using (var data = new SWPEntities())
                {

                    var authorize = await paramAPIlogic.GetDealerParamsByCategoryCode(bookingCreateRequest.DealerID, "AuthBooking", "Requires_Auth");

                    var note = authorize?.PARAM_VALUE == "Y" ? $@"Test Drive booking(Authorization) - {bookingCreateRequest.vehicleDetail.BRAND} -{bookingCreateRequest.vehicleDetail.MODEL_DESC} Reg No:{bookingCreateRequest.vb_vehiclesdto.REG_NR} - ({bookingCreateRequest.contactdto.ID}) - Contact: {bookingCreateRequest.contactdto.TITLE} {bookingCreateRequest.contactdto.LAST_NAME} {bookingCreateRequest.contactdto.MOBILE} - Authorization"
                        : $@"Test Drive booking(Pending) - {bookingCreateRequest.vehicleDetail.BRAND} -{bookingCreateRequest.vehicleDetail.MODEL_DESC} Reg No:{bookingCreateRequest.vb_vehiclesdto.REG_NR} - ({bookingCreateRequest.contactdto.ID}) -  Contact: {bookingCreateRequest.contactdto.TITLE} {bookingCreateRequest.contactdto.LAST_NAME} {bookingCreateRequest.contactdto.FIRST_NAME} {bookingCreateRequest.contactdto.MOBILE} - Pending";

                    var booking = new VB_BOOKINGS();
                    booking.VB_VEHICLE_ID = bookingCreateRequest.VehicleID;
                    booking.DEALER_ID = bookingCreateRequest.DealerID;
                    booking.START_DATE = bookingCreateRequest.Begin;
                    booking.END_DATE = bookingCreateRequest.End;
                    booking.CONTACT = bookingCreateRequest.FirstName + " " + bookingCreateRequest.LastName;
                    booking.CONTACT_PHONE = bookingCreateRequest.PhoneNumber;
                    booking.COMPLETED_YN = "N";
                    booking.USER_ID = "fduplessis";
                    booking.REASON = "TSTDRV";
                    booking.IdContact = bookingCreateRequest.contactdto.ID;
                    booking.IdStock = bookingCreateRequest.vb_vehiclesdto.ID;
                    booking.BOOKING_STATUS = authorize?.PARAM_VALUE == "Y" ? "Authorization" : "Pending";
                    booking.STATUS = "N";
                    booking.TASK_ID = bookingCreateRequest.taskid;
                    booking.CONTACT_NO = (int)bookingCreateRequest.contactdto.CONTACT_NO;
                    booking.IdContact = bookingCreateRequest.contactdto.ID;
                    booking.IdStock = null;
                    booking.NOTES = note;
                    booking.ODOMETER_READING = bookingCreateRequest.vb_vehiclesdto.CURRENT_ODOMETER_READING;
                    booking.Needs_Auth = authorize?.PARAM_VALUE == "Y" ? true : false; //bookingCreateRequest.needsAUTH ? bookingCreateRequest.needsAUTH : false; 
                    booking.Authenticated = false;
                    booking.License_upload = bookingCreateRequest.License_upload;
                    booking.Created_By = "SWP_API";
                    booking.LeadId = bookingCreateRequest.leadid;

                    booking = data.VB_BOOKINGS.Add(booking);
                    await data.SaveChangesAsync();

                    response.Status = "Success";
                    response.Message = $@"Booking created successfully with booking ID {booking.ID}";
                    response.Booking_ID = booking.ID;


                    
                    response.BOOKINGSDto = VB_BOOKINGSDtoMapper.MapToDto(booking);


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

            return response;

        }

        public async Task<List<VB_BOOKINGSDto>> GetAllBookingsByDealerID(int dealerID)
        {

            try
            {
                var dtos = new List<VB_BOOKINGS>();

                using (var data = new SWPEntities())
                {
                    dtos = await data.VB_BOOKINGS.Where(x => x.DEALER_ID == dealerID).OrderByDescending(x => x.ID).ToListAsync();
                }

                return dtos.Any() ? dtos.Select(x => MapToDto(x)).ToList() : null;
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

        public async Task<List<VB_BOOKINGSDto>> GetVehicleBooking(int vehicleID, int dealerId, DateTime selecteddate)
        {
            try
            {
                var dtos = new List<VB_BOOKINGS>();

                using (var data = new SWPEntities())
                {
                    dtos = await data.VB_BOOKINGS.Where(x => x.DEALER_ID == dealerId && x.VB_VEHICLE_ID == vehicleID
                    && DbFunctions.TruncateTime(x.END_DATE) == selecteddate.Date && DbFunctions.TruncateTime(x.START_DATE) == selecteddate.Date).OrderByDescending(x => x.ID).ToListAsync();
                }

                return dtos.Any() ? dtos.Select(x => MapToDto(x)).ToList() : null;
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

        public async Task<List<VB_BOOKINGSDto>> GetAllBookingsBetweenDates(DateTime FromDate, DateTime ToDate, int DealerID)
        {
            try
            {
                var dtos = new List<VB_BOOKINGS>();

                using (var data = new SWPEntities())
                {
                    dtos = await data.VB_BOOKINGS.Where(x => x.DEALER_ID == DealerID && ((FromDate >= x.START_DATE && ToDate <= x.END_DATE)
                    || (ToDate >= x.START_DATE && ToDate <= x.END_DATE) || (FromDate >= x.START_DATE && FromDate <= x.END_DATE)) && x.BOOKING_STATUS != "Completed"
                    && x.BOOKING_STATUS != "Cancelled").OrderByDescending(x => x.ID).ToListAsync();
                }

                return dtos.Any() ? dtos.Select(x => MapToDto(x)).ToList() : null;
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

        public async Task<AuthorizeBookingResponseList> GetBookingsToAuthorize(int dealerID)
        {

            AuthorizeBookingResponseList authorizeBookingResponse = new AuthorizeBookingResponseList() { Status = "Failed", Message = "Failed to get bookings.", BOOKINGS = null };

            try
            {
                var dtos = new List<VB_BOOKINGS>();

                using (var data = new SWPEntities())
                {
                    dtos = await data.VB_BOOKINGS.Where(x => x.DEALER_ID == dealerID && x.Needs_Auth == true && x.Authenticated == false).OrderByDescending(x => x.ID).ToListAsync();
                }

                authorizeBookingResponse.Status = "Success";
                authorizeBookingResponse.Message = "Bookings retrieved successfully.";
                authorizeBookingResponse.BOOKINGS = dtos.Any() ? dtos.Select(x => MapToDto(x)).ToList() : null;

                return authorizeBookingResponse;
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
                return authorizeBookingResponse;
            }

        }

        public async Task<BookingResponse> AuthorizeBooking(int bookingID)
        {
            BookingResponse response = new BookingResponse() { Status = "Failed", Message = "Failed to authorize booking.", Booking_ID = 0 };

            try
            {
                using (var data = new SWPEntities())
                {
                    var booking = await data.VB_BOOKINGS.FirstOrDefaultAsync(x => x.ID == bookingID);

                    if (booking == null) throw new Exception();

                    booking.BOOKING_STATUS = "Pending";
                    booking.STATUS = "N";
                    booking.NOTES = $@"Test Drive booking (Pending)  - {booking.VB_VEHICLES.VB_VEHICLE_MODEL_MM.BRAND} - {booking.VB_VEHICLES.VB_VEHICLE_MODEL_MM.MODEL_DESC}, Reg No:  ({booking.VB_VEHICLES.REG_NR})  - {booking.CONTACT} - Incomplete";
                    booking.Authenticated = true;

                    await data.SaveChangesAsync();

                    response.Status = "Success";
                    response.Message = $@"Booking authorized successfully with booking ID {booking.ID}";
                    response.Booking_ID = booking.ID;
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

            return response;

        }

        public async Task<List<TimePeriod_string>> GetAvailableHours(List<TimePeriod_hours> timePeriod_Hours, DateTime dateTime)
        {
            List<TimePeriod_hours> periods = new List<TimePeriod_hours>();
            List<TimePeriod_string> timePeriod_Strings = new List<TimePeriod_string>();

            DateTime Begin = new DateTime(2017, 7, 1, 8, 00, 0);
            DateTime End = new DateTime(2017, 7, 1, 17, 00, 0);



            DateTime start = Begin;


            while (start < End)
            {
                DateTime end = start;
                end = end.AddMinutes(15 - end.Minute % 15);
                end = end.AddSeconds(-end.Second);
                if (end > End)
                    end = End;

                TimeSpan t1 = new TimeSpan(start.TimeOfDay.Ticks - (start.TimeOfDay.Ticks % TimeSpan.FromMinutes(15).Ticks));
                TimeSpan t2 = new TimeSpan(end.TimeOfDay.Ticks - (end.TimeOfDay.Ticks % TimeSpan.FromMinutes(15).Ticks));

                periods.Add(new TimePeriod_hours { Begin = t1, End = t2 });
                start = end;
            }
            /* 

                       while (start < End)
                       {
                           DateTime end = start;
                           end = end.AddMinutes(-end.Minute);
                           end = end.AddSeconds(-end.Second - 1);
                           end = end.AddHours(1);
                           if (end > End)
                               end = End;

                           TimeSpan t1 = new TimeSpan(start.TimeOfDay.Ticks - (start.TimeOfDay.Ticks % 600000000));
                           TimeSpan t2 = new TimeSpan(end.TimeOfDay.Ticks - (end.TimeOfDay.Ticks % 600000000));

                           periods.Add(new TimePeriod_hours { Begin = t1, End = t2 });
                           start = end.AddSeconds(1);
                       }*/

            if (dateTime.Date == DateTime.UtcNow.Date)
            {
                TimeSpan mindate = new TimeSpan(07, 00, 0); ;
                TimeSpan maxtime = DateTime.Now.TimeOfDay;

                periods.RemoveAll(x => x.Begin > mindate && x.Begin < maxtime);
                periods.RemoveAll(x => x.End > mindate && x.End < maxtime);

            }

            if (timePeriod_Hours != null)
            {
                foreach (var item in timePeriod_Hours)
                {

                    TimeSpan mindate = item.Begin;
                    TimeSpan maxtime = item.End;

                    periods.RemoveAll(x => x.Begin > mindate && x.Begin < maxtime);
                    periods.RemoveAll(x => x.End > mindate && x.End < maxtime);

                    //need to make additional check for bookings that match the start and end time
                    if (periods.Any(x => x.Begin == mindate))
                    {
                        periods.RemoveAll(x => x.Begin == mindate);
                    }

                    if (periods.Any(x => x.End == maxtime))
                    {
                        periods.RemoveAll(x => x.End == maxtime);
                    }

                }
            }


            //convert to string
            foreach (var item in periods)
            {
                timePeriod_Strings.Add(new TimePeriod_string
                {
                    Begin = string.Format("{0:H:mm:ss}", new DateTime(item.Begin.Ticks)),
                    End = string.Format("{0:H:mm:ss}", new DateTime(item.End.Ticks))
                });

            }

            return timePeriod_Strings;
        }

        public async Task<BookingResponse> ValidateBookingDates(BookingCreateRequest bookingCreateRequest)
        {
            BookingResponse response = new BookingResponse() { Status = "Failed", Message = "Failed to create lead.", Booking_ID = 0 };
            bool bookingexist = false;

            try
            {
                using (var paramApilogic = new ParamsAPILogic())
                using (var data = new SWPEntities())
                {

                    #region check booking time is within dealer time settings
                    var paramapi = await paramApilogic.GetAllParamsForDealerByCategory(0, "TestDrive");

                    if (paramapi == null) throw new Exception();

                    var maxhours = paramapi.FirstOrDefault(x => x.CODE == "max_hours")?.PARAM_VALUE;
                    TimeSpan difference = bookingCreateRequest.End - bookingCreateRequest.Begin;

                    if (difference.TotalHours > Convert.ToInt32(maxhours))
                    {
                        response.Status = "Failed";
                        response.Message = $@"Booking cannot be created. The maximum booking time is {maxhours} hour(s).";
                        response.Booking_ID = 0;
                        return response;
                    }
                    #endregion

                    #region check if start and end date is not past date    
                    if (bookingCreateRequest.Begin < DateTime.Now)
                    {
                        response.Status = "Failed";
                        response.Message = $@"Booking cannot be created. The start date cannot be in the past.";
                        response.Booking_ID = 0;
                        return response;
                    }

                    if (bookingCreateRequest.End < DateTime.Now)
                    {
                        response.Status = "Failed";
                        response.Message = $@"Booking cannot be created. The end date cannot be in the past.";
                        response.Booking_ID = 0;
                        return response;
                    }
                    #endregion

                    #region check if start date is before end date
                    if (bookingCreateRequest.Begin > bookingCreateRequest.End)
                    {
                        response.Status = "Failed";
                        response.Message = $@"Booking cannot be created. The start date cannot be after the end date.";
                        response.Booking_ID = 0;
                        return response;
                    }
                    #endregion

                    #region check if booking is on weekend and allow from 8pm till 5pm
                    if (bookingCreateRequest.Begin.DayOfWeek != DayOfWeek.Saturday || bookingCreateRequest.Begin.DayOfWeek != DayOfWeek.Sunday)
                    {
                        if (bookingCreateRequest.Begin.TimeOfDay < new TimeSpan(8, 0, 0) || bookingCreateRequest.End.TimeOfDay > new TimeSpan(17, 0, 0))
                        {
                            response.Status = "Failed";
                            response.Message = $@"Booking cannot be created. The booking time must be between 8am and 5pm on weekdays.";
                            response.Booking_ID = 0;
                            return response;
                        }
                    }
                    #endregion

                    #region check if booking is on weekend and allow from 8pm till 1pm
                    if (bookingCreateRequest.Begin.DayOfWeek == DayOfWeek.Saturday)
                    {
                        if (bookingCreateRequest.Begin.TimeOfDay < new TimeSpan(8, 0, 0) || bookingCreateRequest.End.TimeOfDay > new TimeSpan(13, 0, 0))
                        {
                            response.Status = "Failed";
                            response.Message = $@"Booking cannot be created. The booking time must be between 8am and 1pm on Saturdays.";
                            response.Booking_ID = 0;
                            return response;
                        }
                    }
                    #endregion

                    #region check if booking is on a sunday and do not allow
                    if (bookingCreateRequest.Begin.DayOfWeek == DayOfWeek.Sunday)
                    {
                        response.Status = "Failed";
                        response.Message = $@"Booking cannot be created. The booking time cannot be on a Sunday.";
                        response.Booking_ID = 0;
                        return response;
                    }
                    #endregion

                    #region check if vehicle is available
                    //check if booking exists for vehicle at the selected time and date
                    // This code checks if there's a booking for a specific vehicle and date, and compares the booking start time with a given datetime
                    // retrieve all bookings for the vehicle and date

                    //add one minute to the start date since booking does not allow for the same start and end date
                    DateTime tempdate = bookingCreateRequest.Begin.AddMinutes(1);

                    var bookings = await data.VB_BOOKINGS //use the tempdate to check if the start date is within the start and end date of the booking
                        .Where(b => tempdate >= b.START_DATE && tempdate <= b.END_DATE
                        && b.DEALER_ID == bookingCreateRequest.DealerID && b.VB_VEHICLE_ID == bookingCreateRequest.VehicleID)
                        .ToListAsync();

                    if (bookings.Count() == 0) //now check if the end date is within the start and end date of the booking
                    {

                        bookings = await data.VB_BOOKINGS
                        .Where(b => bookingCreateRequest.End >= b.START_DATE && bookingCreateRequest.End <= b.END_DATE
                        && b.DEALER_ID == bookingCreateRequest.DealerID && b.VB_VEHICLE_ID == bookingCreateRequest.VehicleID)
                        .ToListAsync();

                        //now lets check for bookings between start and end date
                        if (bookings.Count() == 0)
                        {
                            bookings = await data.VB_BOOKINGS
                            .Where(b => bookingCreateRequest.Begin <= b.START_DATE && bookingCreateRequest.End >= b.END_DATE
                                                       && b.DEALER_ID == bookingCreateRequest.DealerID && b.VB_VEHICLE_ID == bookingCreateRequest.VehicleID)
                            .ToListAsync();
                        }

                    }

                    if (bookings.Count() > 0)
                    {
                        bookingexist = true;
                    }

                    if (bookingexist)
                    {
                        response.Status = "Failed";
                        response.Message = $@"Booking already exists for vehicle at the selected time and date.";
                        response.Booking_ID = 0;
                        return response;
                    }
                    #endregion

                    response.Status = "Success";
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

            return response;

        }


    }
}
