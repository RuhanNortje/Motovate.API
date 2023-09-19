using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.Shared.Handlers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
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

        public async Task<VB_VEHICLESDto> GetVehicleByID(int vehicleID, int dealerid)
        { 
        
            try
            {
                using (var data = new SWPEntities())
                {
                    var vehicle = await data.VB_VEHICLES.FirstOrDefaultAsync(x => x.ID == vehicleID && x.DEALER_ID == dealerid);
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
    }
}
