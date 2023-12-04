using SWP_API.DAL;
using SWP_API.DAL.Interfaces;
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
    public class ParameterLogic : LogicBase<ParameterDto, PARAMS_PRO>
    {
        public async Task<List<ParameterDto>> GetAllByDealerId(int dealerId)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var dtos = new List<ParameterDto>();
                    var models = await data.PARAMS_PRO.Where(p => p.DEALER_ID == 0 || p.DEALER_ID == dealerId)
                        .OrderByDescending(p => p.DEALER_ID)
                        .GroupBy(p => p.CODE)
                        .SelectMany(p => p)
                        .ToListAsync();
                    if (models.Any())
                    {
                        dtos.AddRange(models.Select(model => MapToDto(model)));
                    }
                    return dtos;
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
                return null;
            }
        }
        public async Task<List<ParameterDto>> GetAllByCategoryONLY(string Category, string Code)
        {
            try
            {
                var dtos = new List<PARAMS_PRO>();

                using (var data = new SWPEntities())
                {
                    dtos = await data.PARAMS_PRO.Where(p => p.CATEGORY.ToLower() == Category.ToLower() && p.CODE.ToLower() == Code.ToLower() && p.DEALER_ID > 0 && p.PARAM_VALUE == "Y").ToListAsync();                   
                }               

                return dtos.Any() ? dtos.Select(x => MapToDto(x)).ToList() : null;
            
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
                return null;
            }
        }

        public async Task<ParameterDto> GetByCategoryCodeAndDealerId(string category, string code, int dealerId, bool searchDefaults)
        {
            try
            {
                PARAMS_PRO model;
                if (searchDefaults)
                {                   

                    using (var data = new SWPEntities())
                    {
                        //var check = await data.PARAMS_PRO.FirstOrDefaultAsync(p => p.CATEGORY == category && p.CODE == code)
                        model = await data.PARAMS_PRO.FirstOrDefaultAsync(x => x.CATEGORY == category && x.CODE == code
                        && (x.DEALER_ID == 0 || x.DEALER_ID == dealerId));                                                                                                                                                                   
                        
                    }
                        
                }
                else
                {

                    using(var data = new SWPEntities())
                    {
                        model = await data.PARAMS_PRO.FirstOrDefaultAsync(x => x.CATEGORY == category && x.CODE == code
                                               && x.DEALER_ID == dealerId);
                    }   
                     
                }

                return model != null ? MapToDto(model) : null;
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
                return null;
            }

        }
    }
}
