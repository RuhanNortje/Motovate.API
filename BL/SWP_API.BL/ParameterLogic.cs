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
        public async Task<List<ParameterDto>> GetAllByCategoryONLY(string Category, string Code)
        {
            try
            {
                var dtos = new List<PARAMS_PRO>();

                using (var data = new SWPEntities())
                {
                    dtos = await data.PARAMS_PRO.Where(p => p.CATEGORY == Category && p.CODE == Code && p.DEALER_ID > 0 && p.PARAM_VALUE == "Y").ToListAsync();                   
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
    }
}
