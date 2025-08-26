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
    public class LeadNotificationsLogic : LogicBase<LeadNotificationsDto, LEAD_NOTIFICATIONS>
    {
        public async Task<LeadNotificationsDto> LogNotification(LeadNotificationsDto request)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    LeadNotificationsDto returnData = new LeadNotificationsDto();
                    var modelMap = MapToModel(request);

                    if (request.ID <= 0)
                    {
                        //create
                        var result = data.LEAD_NOTIFICATIONS.Add(modelMap);
                        await data.SaveChangesAsync();
                        if (result?.ID > 0)
                        {
                            returnData = MapToDto(result);
                        }
                    }
                    else
                    {
                        //Update
                        var target = await data.LEAD_NOTIFICATIONS.FirstOrDefaultAsync(x => x.ID == modelMap.ID);
                        DataHandlerBase<LEAD_NOTIFICATIONS> dataHandler = new DataHandlerBase<LEAD_NOTIFICATIONS>();
                        if (await dataHandler.UpdateIfDifferent(target, modelMap))
                        {
                            returnData = MapToDto(modelMap);
                        }
                        await data.SaveChangesAsync();
                    }

                    return returnData;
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
    }
}
