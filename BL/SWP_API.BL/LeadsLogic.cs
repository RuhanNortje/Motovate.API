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
    public class LeadsLogic : LogicBase<LeadsDto, LEAD>
    {
        public async Task<LeadsDto> GetByLeadID(int ID)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var lead = await data.LEADS.FirstOrDefaultAsync(x => x.ID == ID);
                    return lead != null ? MapToDto(lead) : null;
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
        public async Task<LeadsResponse> SubmitLead(LeadsRequest request)
        {
            LeadsResponse response = new LeadsResponse() { Status = "Failed", Message = "Failed to create lead.", SWP_Lead_ID = 0 };
            try
            {
                using (var data = new SWPEntities())
                {
                    using (var dealerLogic = new DealerLogic())
                    using (var leadCategoryLogic = new LeadCategoryLogic())
                    using (var leadSourceLogic = new LeadSourceLogic())
                    {

                       

                        //Need to get the dealer from dealercode as well as lead category
                        DealerDto dealer = await dealerLogic.GetWithDealerCode(new DealerDto() { DEALER_CODE = request.SWP_DealerCode });
                        if (dealer == null)
                        {
                            response.Message = $@"Failed to retrieve a dealer with code {request.SWP_DealerCode}";
                        }
                        else
                        {
                            LeadCategoryDto leadCategory = new LeadCategoryDto() { DEALER_ID = dealer.DEALER_ID, DESCRIPTION = request.LEAD_CategoryDescription };
                            leadCategory = await leadCategoryLogic.CreateOrUpdateWithCheck(leadCategory);
                            if (leadCategory == null)
                            {
                                response.Message = "Failed to process lead category";
                            }
                            else
                            {
                                //Need to get the lead source, based on the Integration_Company doing the request
                                LeadSourceDto leadSource = await leadSourceLogic.GetByLeadSourceName(request.Integration_Company);
                                if (leadSource == null)
                                {
                                    response.Message = "Failed to get lead source by name";
                                }
                                else
                                {
                                    var modelMap = LeadsDtoMapper.MapRequestDtoToModel(request);
                                    modelMap.LEAD_CATEGORY_ID = leadCategory.ID;
                                    modelMap.DEALER_ID = dealer.DEALER_ID;
                                    modelMap.IdLeadSource = leadSource.ID;

                                    var result = data.LEADS.Add(modelMap);
                                    await data.SaveChangesAsync();
                                    if (result?.ID > 0)
                                    {
                                        response.SWP_Lead_ID = result.ID;
                                        response.Message = "Lead created successfully.";
                                        response.Status = "Success";

                                    }
                                    else
                                    {
                                        response.Message = "Failed to create lead";
                                    }
                                }

                            }
                        }


                        return response;
                    }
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
                return response;
            }


        }
    }
}
