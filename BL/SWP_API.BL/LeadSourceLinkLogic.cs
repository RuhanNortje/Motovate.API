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
    public class LeadSourceLinkLogic : LogicBase<Leads_Sources_LinkDto, Leads_Sources_Link>
    {
      
        public async Task<List<Leads_Sources_LinkDto>> GetLeadLinkedSources(int idLead)
        {

            try
            {
                using (var data = new SWPEntities())
                {

                    var result = await data.Leads_Sources_Link.Where(x => x.IdLead == idLead).ToListAsync();
                    return result?.Any() == true ? result.Select(x => Leads_Sources_LinkDtoMapper.MapToDto(x)).ToList() : null;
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
