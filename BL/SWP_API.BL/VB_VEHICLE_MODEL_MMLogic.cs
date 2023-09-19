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
    public class VB_VEHICLE_MODEL_MMLogic : LogicBase<VB_VEHICLE_MODEL_MMDto, VB_VEHICLE_MODEL_MM>
    {

        public async Task<VB_VEHICLE_MODEL_MMDto> GetVehicleModelByID(int vehicleModelID)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var vehiclemodel = await data.VB_VEHICLE_MODEL_MM.FirstOrDefaultAsync(x => x.ID == vehicleModelID);
                    return vehiclemodel != null ? MapToDto(vehiclemodel) : null;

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

        public async Task<List<VB_VEHICLE_MODEL_MMDto>> GetAllVehicleModels()
        {
            try
            {
                var dtos = new List<VB_VEHICLE_MODEL_MM>();

                using (var data = new SWPEntities())
                {
                    dtos = await data.VB_VEHICLE_MODEL_MM.OrderByDescending(x => x.ID).ToListAsync();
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

        public async Task<List<VB_VEHICLE_MODEL_MMDto>> GetVehicleModelsByBrand(string brand)
        {
            try
            {
                var dtos = new List<VB_VEHICLE_MODEL_MM>();

                using (var data = new SWPEntities())
                {
                    dtos = await data.VB_VEHICLE_MODEL_MM.Where(x => x.BRAND.ToLower() == brand.ToLower()).ToListAsync();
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
