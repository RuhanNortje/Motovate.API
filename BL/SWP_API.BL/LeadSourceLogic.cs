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
    public class LeadSourceLogic : LogicBase<LeadSourceDto, LEAD_SOURCES>
    {
        public async Task<LeadSourceDto> GetByLeadSourceID(int ID)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    var result = await data.LEAD_SOURCES.FirstOrDefaultAsync(x => x.ID == ID);
                    return result != null ? MapToDto(result) : null;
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
        public async Task<LeadSourceDto> GetByLeadSourceName(string SourceName)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    var result = await data.LEAD_SOURCES.FirstOrDefaultAsync(x => x.Source_Name == SourceName);
                    return result != null ? MapToDto(result) : null;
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
