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
    public class DealerLogic : LogicBase<DealerDto, DEALER>
    {
        public async Task<DealerDto> GetWithDealerCode(DealerDto request)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    var dealer = await data.DEALERS.FirstOrDefaultAsync(x => x.DEALER_CODE == request.DEALER_CODE);
                    return dealer != null ? MapToDto(dealer) : null;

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
        public async Task<DealerDto> GetByDealerID(DealerDto request)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    var dealer = await data.DEALERS.FirstOrDefaultAsync(x => x.DEALER_ID == request.DEALER_ID);
                    return dealer != null ? MapToDto(dealer) : null;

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
