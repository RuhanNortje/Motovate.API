using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.Shared.Handlers;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SWP_API.BL
{
    public class VB_BookingLogic : LogicBase<VB_BOOKINGSDto,VB_BOOKINGS>
    {

        public async Task<BookingResponse> CreateBooking(BookingCreateRequest bookingCreateRequest)
        {
            BookingResponse response = new BookingResponse() { Status = "Failed", Message = "Failed to create lead.", Booking_ID = 0 };

            try
            {
                using (var vehicleLogic = new VB_VEHICLESLogic())
                using (var vehicleModelLogic = new VB_VEHICLE_MODEL_MMLogic())
                using (var contactlogiic = new ContactLogic())
                using (var tasklogic = new TaskLogic())
                using (var data = new SWPEntities())
                {

                    var vehicle = await vehicleLogic.GetVehicleByID(bookingCreateRequest.VehicleID, bookingCreateRequest.DealerID);

                    var vehiclemodel = await vehicleModelLogic.GetVehicleModelByID(vehicle.MODEL_ID);

                    if (vehicle == null || vehiclemodel == null) throw new Exception();

                    var contactresponse = await contactlogiic.CheckIfContactExistsWithIDLastNameEmailMobile(bookingCreateRequest);

                    // add if statment here tomorrow to check if contact exists, if not create new contact and add to booking
                    if (contactresponse.Status != "Failed")
                    {
                        var contact = contactlogiic.GetContactByID(contactresponse.Contact_ID, bookingCreateRequest.DealerID);

                        if (contact == null) throw new Exception();

                        //create task
                        TaskRequest taskRequest = new TaskRequest()
                        { 
                            Contact_No = (int)contact.CONTACT_NO,
                            dealerId = bookingCreateRequest.DealerID,
                            endDate = bookingCreateRequest.End,
                            startdate = bookingCreateRequest.Begin,
                            idContact = contact.ID,
                        };
                        var task = tasklogic.CreateTask(taskRequest);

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
                        booking.IdContact = contact.ID;
                        booking.IdStock = vehicle.ID;   
                        booking.BOOKING_STATUS = "Pending";
                        booking.STATUS = "N";
                        booking.TASK_ID = task.ID;
                        booking.CONTACT_NO = (int)contact.CONTACT_NO;
                        booking.IdContact = contact.ID; 
                        booking.IdStock = null;
                        booking.NOTES = $@"Booking (Pending) - {vehiclemodel.BRAND} - {vehiclemodel.MODEL_DESC}, Reg No:  ({vehicle.REG_NR})  - {bookingCreateRequest.FirstName + " " + bookingCreateRequest.LastName} - Incomplete";
                        booking.ODOMETER_READING = vehicle.CURRENT_ODOMETER_READING;


                        data.VB_BOOKINGS.Add(booking);
                        await data.SaveChangesAsync();

                        response.Status = "Success";
                        response.Message = $@"Booking created successfully with booking ID {booking.ID}";
                        response.Booking_ID = booking.ID;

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
                    && DbFunctions.TruncateTime(x.END_DATE) == selecteddate).OrderByDescending(x => x.ID).ToListAsync();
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


        public async Task<List<TimePeriod_hours>> GetAvailableHours(TimeSpan mindate, TimeSpan maxtime)
        {

            TimePeriod_hours period = new TimePeriod_hours();
            period.Begin = new DateTime(2017, 7, 1, 8, 00, 0);
            period.End = new DateTime(2017, 7, 1, 17, 00, 0);

            DateTime start = period.Begin;

            List<TimePeriod_hours> periods = new List<TimePeriod_hours>();
            while (start < period.End)
            {
                DateTime end = start;
                end = end.AddMinutes(-end.Minute);
                end = end.AddSeconds(-end.Second - 1);
                end = end.AddHours(1);
                if (end > period.End)
                    end = period.End;

                periods.Add(new TimePeriod_hours { Begin = start, End = end });
                start = end.AddSeconds(1);
            }

            periods.RemoveAll(x => x.Begin.TimeOfDay > mindate && x.Begin.TimeOfDay < maxtime);
            periods.RemoveAll(x => x.End.TimeOfDay > mindate && x.End.TimeOfDay < maxtime);


            return periods;
        }

    }
}
