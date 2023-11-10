using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.Shared.BaseClasses;
using SWP_API.Shared.Enums;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
using SWP_API.Shared.RequestObjects;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Configuration;
using System.Data.Entity.Validation;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Xsl;
using ExpertPdf.HtmlToPdf;
using System.Xml;
using SWP_API.Models.ResponseObjects;
using SWP_API.Models.RequestObjects;
using SWP_API.BL.Features;

namespace SWP_API.BL
{
    public class QuoteLogic : LogicBase<QuoteDto, QUOTE>
    {
        public async Task<QuoteDto> GetByQuoteID(int IdQuote)
        {
            try
            {

                using (var data = new SWPEntities())
                {

                    var results = await Repository.SearchFirstAsync(x => x.ID == IdQuote);

                    return results != null ? MapToDto(results) : null;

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

        public async Task<PdfResopnse> ProcessAndReturnQuoteDocument(QuoteDto quoteDto, DocumentTypeEnum docType, XmlDocument xmlDocument, string DealDocumentationPath)
        {
            var pdfResopnse = await GeneratePdfDocument(new PdfRequest()
            {
                quoteDto = quoteDto,
                DealerID = quoteDto.DEALER_ID,
                DocumentTypeId = (int)docType,
                DocumentTypeShortDescription = docType.Description(),
                XslName = docType.Equals(DocumentTypeEnum.Quote) ? "quote" : "otp",
                DealDocumentationPath = DealDocumentationPath,
                xmlForDocument = xmlDocument
            });
            return pdfResopnse;
        }


        public async Task<PdfResopnse> GeneratePdfDocument(PdfRequest request)
        {
            var response = new PdfResopnse
            {
                DocumentTypeShortDescription = request.DocumentTypeShortDescription,
                DocumentTypeId = request.DocumentTypeId,
                QuoteId = request.quoteDto.ID
            };
            try
            {

                if (request.XslName == "otp" || request.XslName == "quote")
                {
                    ParameterDto templateToUse = null;
                    using (var pLogic = new ParameterLogic())
                    {
                        string QuoteForSpecificDealer = (await pLogic.GetByCategoryCodeAndDealerId("QUOTES", "Allow_Quote_For_Specific_Dealer", request.DealerID, false))?.PARAM_VALUE ?? "N";
                        if (QuoteForSpecificDealer == "Y")
                        {
                            int QuotedDealerID = Convert.ToInt32(request.quoteDto.Quoted_DealerID);
                            templateToUse = await pLogic.GetByCategoryCodeAndDealerId("System", "QUOTE_TEMPLATES", QuotedDealerID, true);
                        }
                        else
                        {
                            templateToUse = await pLogic.GetByCategoryCodeAndDealerId("System", "QUOTE_TEMPLATES", request.DealerID, true);
                        }
                    }
                    if (templateToUse != null)
                    {
                        if (templateToUse.PARAM_VALUE != "Default")
                        {
                            request.XslName = templateToUse.PARAM_VALUE + "_" + request.XslName;
                        }
                    }
                }

                var pdf = new PdfGenerator();

                return pdf.CreatePdfDocumentAndReturnFileName(request);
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
                return response;
            }
        }

        

    }
}
