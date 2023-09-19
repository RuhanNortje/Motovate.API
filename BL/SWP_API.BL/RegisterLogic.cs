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
        public RegisterDto GetNextRegisterNumberByDealerIdAndFlag(int dealerId, string flag, RequestBase requestBase)
        {
            try
            {
                var item = Repository.SearchFirst(p => p.DEALER_ID == dealerId && p.FLAG == flag);
                int? original = null;
                if (item == null)
                {
                    item = Repository.Add(new REGISTER
                    {
                        DEALER_ID = dealerId,
                        FLAG = flag,
                        NEXT_NUMBER = 1
                    }, requestBase);
                }

                var updatedItem = item;
                original = updatedItem.NEXT_NUMBER;
                updatedItem.NEXT_NUMBER = item.NEXT_NUMBER + 1;
                updatedItem = Repository.Update(updatedItem.IdRegister, updatedItem, requestBase);
                var dto = MapToDto(item);
                if (original.HasValue)
                {
                    dto.NEXT_NUMBER = original.Value;
                }

                return dto;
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
