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
    public class LeadCategoryLogic : LogicBase<LeadCategoryDto, LEAD_CATEGORIES>
    {
        public async Task<LeadCategoryDto> CreateOrUpdateWithCheck(LeadCategoryDto request)
        {

            try
            {
                using (var data = new SWPEntities())
                {

                    //Check if this lead category exists else create
                    request.DESCRIPTION = request.DESCRIPTION.Trim();

                    var cat = await data.LEAD_CATEGORIES.FirstOrDefaultAsync(x => string.Compare(x.DESCRIPTION.Trim(), request.DESCRIPTION, StringComparison.OrdinalIgnoreCase) == 0 && x.DEALER_ID == request.DEALER_ID);
                    if (cat != null)
                    {
                        return MapToDto(cat);
                    }
                    else
                    {
                        LEAD_CATEGORIES LeadToCreate = MapToModel(request);
                        LeadToCreate = data.LEAD_CATEGORIES.Add(LeadToCreate);
                        await data.SaveChangesAsync();

                        if (LeadToCreate?.ID > 0)
                        {
                            return MapToDto(LeadToCreate);
                        }
                        
                    }
                    return null;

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

        public async Task<LeadCategoryDto> GetByDealerIDAndDescription(int dealerId, string Description)
        {
            try
            {
                var request = new LeadCategoryDto
                {
                    DEALER_ID = dealerId,
                    DESCRIPTION = Description,
                    DELETED_YN = "N"
                };  

                using (var data = new SWPEntities())
                {

                    //Check if this lead category exists else create

                    var cat = await data.LEAD_CATEGORIES.FirstOrDefaultAsync(x => string.Compare(x.DESCRIPTION.Trim(), Description, StringComparison.OrdinalIgnoreCase) == 0 && x.DEALER_ID == dealerId);
                    if (cat != null)
                    {
                        return MapToDto(cat);
                    }
                    else
                    {
                         
                        var LeadToCreate = await CreateOrUpdateWithCheck(request);
                         return LeadToCreate;

                    }
                    return null;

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
    }
}
