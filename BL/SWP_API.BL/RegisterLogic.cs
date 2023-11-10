using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.Shared.BaseClasses;
using SWP_API.Shared.Handlers;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.BL
{
    public class RegisterLogic : LogicBase<RegisterDto, REGISTER>
    {
        public async Task<RegisterDto> GetNextRegisterNumberByDealerIdAndFlag(int dealerId, string flag, RequestBase requestBase)
        {
            try
            {
                var item = await Repository.SearchFirstAsync(p => p.DEALER_ID == dealerId && p.FLAG == flag);
                int? original = null;
                if (item == null)
                {
                    item = await Repository.AddAsync(new REGISTER
                    {
                        DEALER_ID = dealerId,
                        FLAG = flag,
                        NEXT_NUMBER = 1
                    }, requestBase);
                }

                var updatedItem = item;
                original = updatedItem.NEXT_NUMBER;
                updatedItem.NEXT_NUMBER = item.NEXT_NUMBER + 1;
                updatedItem = await Repository.UpdateAsync(updatedItem.IdRegister, updatedItem, requestBase);
                var dto = MapToDto(item);
                if (original.HasValue)
                {
                    dto.NEXT_NUMBER = original.Value;
                }

                return dto;
            }
            catch (DbEntityValidationException dbx)
            {
                // Handle DbEntityValidationException asynchronously if needed.
                var errorMessages = dbx.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => x.ErrorMessage);

                var fullErrorMessage = string.Join("; ", errorMessages);
                var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

                throw new System.Exception(exceptionMessage);
            }
            catch (System.Exception ex)
            {
                // Handle other exceptions asynchronously if needed.
                ErrorHandler.LogException(ex);
                return null;
            }
        }
    }
}
