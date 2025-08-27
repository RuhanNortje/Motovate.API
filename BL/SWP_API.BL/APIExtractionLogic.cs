using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.SAP;
using SWP_API.SAP.RequestObjects;
using SWP_API.Shared.BaseClasses;
using SWP_API.Shared.Enums;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
using SWP_API.Shared.RequestObjects;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SWP_API.Models.LeadsDto;

namespace SWP_API.BL
{
    public class APIExtractionLogic : LogicBase<APIExtractionDto, sp_APIExtract_ContactQuoteDetails_Result>
    {
        public async Task<ExtractionResponse> GetContactQuoteDetails(ExtractionRequest request)
        {
            ExtractionResponse response = new ExtractionResponse() { Message = "Failed" };
            try
            {
                using (var data = new SWPEntities())
                {
                    var details = data.sp_APIExtract_ContactQuoteDetails(request.FromDate, request.ToDate, request.DealerIdsCommaSep).ToList();

                    if (details?.Any() == true)
                    {
                        response.Message = $@"Records found: {details.Count}";
                        response.Data = details.Select(x => MapToDto(x)).ToList();
                    }
                    else
                    {
                        response.Message = "No records found for the provided criteria.";
                        response.Data = new List<APIExtractionDto>();
                    }

                    return response;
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
