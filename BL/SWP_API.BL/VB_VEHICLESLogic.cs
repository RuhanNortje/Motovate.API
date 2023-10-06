using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.Shared.Handlers;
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
    public class VB_VEHICLESLogic : LogicBase<VB_VEHICLESDto, VB_VEHICLES>
    {

        public async Task<List<VB_VEHICLESDto>> GetAllVehiclesByDealerID(int dealerID)
        {
            try
            {
                var dtos = new List<VB_VEHICLES>();

                using (var data = new SWPEntities())
                { 
                    dtos = await data.VB_VEHICLES.Where(x => x.DEALER_ID == dealerID).OrderByDescending(x => x.ID).ToListAsync();                 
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

        public async Task<VB_VEHICLESDto> GetVehicleByID(int vehicleID)
        { 
        
            try
            {
                using (var data = new SWPEntities())
                {
                    var vehicle = await data.VB_VEHICLES.FirstOrDefaultAsync(x => x.ID == vehicleID);
                    return vehicle != null ? MapToDto(vehicle) : null;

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

        public async Task<List<VB_VEHICLESDto>> GetVEHICLESByModel()
        {
            try
            {
                var dtos = new List<VB_VEHICLES>();

                using (var data = new SWPEntities())
                {
                    using (var bookinglogic = new VB_BookingLogic())
                    {
                        // var bookings = await bookinglogic.GetAllBookingsByDealerID(94);
                        //var booking = await bookinglogic.GetVehicleBooking(22,94, DateTime.Parse("09/14/2023"));
                        dtos = await data.VB_VEHICLES.OrderByDescending(x => x.ID).ToListAsync();
                    }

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

        public async Task<List<VB_VEHICLESDto>> GetAvailableVehiclesByDate(DateTime selectedDate, int dealerID)
        {
           
            try
            {
                var dtos = new List<VB_VEHICLES>();
                var dealerIDs = new List<int>();

                using (var bookinglogic = new VB_BookingLogic())
                using (var data = new SWPEntities())
                {
                    var ToDate = DateTime.Now;   
                    var bookings = await bookinglogic.GetAllBookingsBetweenDates(selectedDate, ToDate, dealerID);

                    List<int?> bookedVehicleIds = bookings?.Select(x => x.VB_VEHICLE_ID).ToList() ?? new List<int?> { 0 };
                 
                    //Get All available vehicles that is not booked or has a pending/issued awaiting return time for the date range selected
                    var AvailableVehicles = GetAllVehiclesByDealerIDandUserID(dealerID, "").Where(x => x.STATUS != "Discarded").ToList();

                    if (AvailableVehicles.Any())
                        dealerIDs = AvailableVehicles.Select(x => x.DEALER_ID).ToList();

                    dtos = await (from m in data.VB_VEHICLES where dealerIDs.Contains(m.DEALER_ID) select m).ToListAsync();   

                    return dtos.Any() ? dtos.Select(x => MapToDto(x)).ToList() : null;  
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

        public List<VB_VEHICLESPDto> GetAllVehiclesByDealerIDandUserID(int DealerID, string UserID)
        {
            try
            {
                VB_VEHICLESPDtoMapper Mapper = new VB_VEHICLESPDtoMapper();
                List<SP_GETVBVehicles_Result> result = new List<SP_GETVBVehicles_Result>();
                var dtos = new List<VB_VEHICLESPDto>();

                using (var data = new SWPEntities())
                {
                    result = data.SP_GETVBVehicles(DealerID, UserID).ToList();
                    if (result.Any())
                    {
                        foreach (var item in result)
                        {
                            if (item.DEALER_ID != DealerID)
                            {
                                item.STATUS = "Transferred";
                            }
                            else
                            {
                                switch (item.STATUS)
                                {
                                    case "A":
                                        item.STATUS = "Available";
                                        break;
                                    case "L":
                                        item.STATUS = "Loaned Out (Issued Awaiting Return)";
                                        break;
                                    case "T":
                                        item.STATUS = "Test Drive (Issued Awaiting Return)";
                                        break;
                                    case "R":
                                        item.STATUS = "Reserved (Issued Awaiting Return)";
                                        break;
                                    case "U":
                                        item.STATUS = "Un-Available";
                                        break;
                                    case "D":
                                        item.STATUS = "Discarded";
                                        break;
                                    case "F":
                                        item.STATUS = "Transferred";
                                        break;
                                    case "S":
                                        item.STATUS = "Returned From Transfer Dealer";
                                        break;
                                }
                            }
                            dtos.Add(Mapper.MapToDto(item));
                        }

                    }

                }
                return dtos;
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
