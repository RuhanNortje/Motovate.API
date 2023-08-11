using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.Shared.Handlers;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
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
                                    LEAD result = new LEAD();
                                    var modelMap = LeadsDtoMapper.MapRequestDtoToModel(request);
                                    modelMap.LEAD_CATEGORY_ID = leadCategory.ID;
                                    modelMap.DEALER_ID = dealer.DEALER_ID;
                                    modelMap.IdLeadSource = leadSource.ID;


                                    //Validate if we already received this lead...And only in unallocated state can we update the lead information.
                                    var existingLead = await data.LEADS.FirstOrDefaultAsync(x => x.SAP_LEADS_NUMBER == modelMap.SAP_LEADS_NUMBER);
                                    if (existingLead != null && (existingLead?.ALLOCATED_YN == "N" || existingLead?.ALLOCATED_YN == null))
                                    {
                                        //Update the lead information
                                        existingLead.TITLE = modelMap.TITLE;
                                        existingLead.FIRST_NAME = modelMap.FIRST_NAME;
                                        existingLead.LAST_NAME = modelMap.LAST_NAME;
                                        existingLead.EMAIL_ADDRESS = modelMap.EMAIL_ADDRESS;
                                        existingLead.MOBILE = modelMap.MOBILE;
                                        existingLead.LEAD_CATEGORY_ID = leadCategory.ID;
                                        existingLead.ID_NUMBER = modelMap.ID_NUMBER;
                                        existingLead.TELW = modelMap.TELW;
                                        existingLead.TELH = modelMap.TELH;
                                        existingLead.BRAND = modelMap.BRAND;
                                        existingLead.MODEL_DESC = modelMap.MODEL_DESC;
                                        existingLead.SERIES_DESC = modelMap.SERIES_DESC;
                                        existingLead.VinNumber = modelMap.VinNumber;
                                        existingLead.CHASSIS_NO = modelMap.CHASSIS_NO;
                                        existingLead.LEAD_DESC = modelMap.LEAD_DESC;
                                        existingLead.REMARK = modelMap.REMARK;

                                        result = existingLead;
                                        response.Message = $@"Lead with number {result.SAP_LEADS_NUMBER} has been found in an unallocated state and information updated successfully.";
                                        response.Status = "Success";
                                        await data.SaveChangesAsync();
                                    }
                                    else if (existingLead == null)
                                    {
                                        result = data.LEADS.Add(modelMap);
                                        response.Message = "Lead created successfully.";
                                        response.Status = "Success";
                                        await data.SaveChangesAsync();
                                    }
                                    else
                                    {
                                        result = existingLead;
                                        response.Message = $@"Lead with number {result.SAP_LEADS_NUMBER} has been found in an uneditable state. No action or information updated on this lead.";
                                        response.Status = "Failed";
                                    }

                                    if (result?.ID > 0)
                                    {
                                        response.SWP_Lead_ID = result.ID;
                                    }
                                    else
                                    {
                                        response.Message = "Failed to create lead";
                                        response.Status = "Failed";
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
        public async Task<LeadsResponse> SubmitLead(LeadsRequestSalesForce request)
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
                                    LEAD result = new LEAD();
                                    var modelMap = LeadsDtoMapper.MapRequestDtoToModel(request);
                                    modelMap.LEAD_CATEGORY_ID = leadCategory.ID;
                                    modelMap.DEALER_ID = dealer.DEALER_ID;
                                    modelMap.IdLeadSource = leadSource.ID;


                                    //Validate if we already received this lead...And only in unallocated state can we update the lead information.
                                    var existingLead = await data.LEADS.FirstOrDefaultAsync(x => x.SAP_LEADS_NUMBER == modelMap.SAP_LEADS_NUMBER);
                                    if (existingLead != null && (existingLead?.ALLOCATED_YN == "N" || existingLead?.ALLOCATED_YN == null))
                                    {
                                        //Update the lead information
                                        existingLead.TITLE = modelMap.TITLE;
                                        existingLead.FIRST_NAME = modelMap.FIRST_NAME;
                                        existingLead.LAST_NAME = modelMap.LAST_NAME;
                                        existingLead.EMAIL_ADDRESS = modelMap.EMAIL_ADDRESS;
                                        existingLead.MOBILE = modelMap.MOBILE;
                                        existingLead.LEAD_CATEGORY_ID = leadCategory.ID;
                                        existingLead.ID_NUMBER = modelMap.ID_NUMBER;
                                        existingLead.TELW = modelMap.TELW;
                                        existingLead.TELH = modelMap.TELH;
                                        existingLead.BRAND = modelMap.BRAND;
                                        existingLead.MODEL_DESC = modelMap.MODEL_DESC;
                                        existingLead.SERIES_DESC = modelMap.SERIES_DESC;
                                        existingLead.VinNumber = modelMap.VinNumber;
                                        existingLead.CHASSIS_NO = modelMap.CHASSIS_NO;
                                        existingLead.LEAD_DESC = modelMap.LEAD_DESC;
                                        existingLead.REMARK = modelMap.REMARK;
                                        existingLead.SF_ID = modelMap.SF_ID;
                                        existingLead.Vehicle_Category = modelMap.Vehicle_Category;
                                        existingLead.Stock_ID = modelMap.Stock_ID;
                                        existingLead.Configuration_Code = modelMap.Configuration_Code;

                                        result = existingLead;
                                        response.Message = $@"Lead with number {result.SAP_LEADS_NUMBER} has been found in an unallocated state and information updated successfully.";
                                        response.Status = "Success";
                                        await data.SaveChangesAsync();
                                    }
                                    else if (existingLead == null)
                                    {
                                        result = data.LEADS.Add(modelMap);
                                        response.Message = "Lead created successfully.";
                                        response.Status = "Success";
                                        await data.SaveChangesAsync();
                                    }
                                    else
                                    {
                                        result = existingLead;
                                        response.Message = $@"Lead with number {result.SAP_LEADS_NUMBER} has been found in an uneditable state. No action or information updated on this lead.";
                                        response.Status = "Failed";
                                    }

                                    if (result?.ID > 0)
                                    {
                                        response.SWP_Lead_ID = result.ID;
                                    }
                                    else
                                    {
                                        response.Message = "Failed to create lead";
                                        response.Status = "Failed";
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
        public async Task<LeadsResponse> SubmitLeadWithProcessing(LeadsRequest request)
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
                                    LEAD result = new LEAD();
                                    var modelMap = LeadsDtoMapper.MapRequestDtoToModel(request);
                                    modelMap.LEAD_CATEGORY_ID = leadCategory.ID;
                                    modelMap.DEALER_ID = dealer.DEALER_ID;
                                    modelMap.IdLeadSource = leadSource.ID;


                                    //Validate if we already received this lead...And only in unallocated state can we update the lead information.
                                    var existingLead = await data.LEADS.FirstOrDefaultAsync(x => x.SAP_LEADS_NUMBER == modelMap.SAP_LEADS_NUMBER);
                                    if (existingLead?.ALLOCATED_YN == "N" || existingLead?.ALLOCATED_YN == null)
                                    {
                                        //Update the lead information
                                        existingLead.TITLE = modelMap.TITLE;
                                        existingLead.FIRST_NAME = modelMap.FIRST_NAME;
                                        existingLead.LAST_NAME = modelMap.LAST_NAME;
                                        existingLead.EMAIL_ADDRESS = modelMap.EMAIL_ADDRESS;
                                        existingLead.MOBILE = modelMap.MOBILE;
                                        existingLead.LEAD_CATEGORY_ID = leadCategory.ID;
                                        existingLead.ID_NUMBER = modelMap.ID_NUMBER;
                                        existingLead.TELW = modelMap.TELW;
                                        existingLead.TELH = modelMap.TELH;
                                        existingLead.BRAND = modelMap.BRAND;
                                        existingLead.MODEL_CODE = modelMap.MODEL_CODE;
                                        existingLead.MODEL_DESC = modelMap.MODEL_DESC;
                                        existingLead.SERIES_CODE = modelMap.SERIES_CODE;
                                        existingLead.SERIES_DESC = modelMap.SERIES_DESC;
                                        existingLead.VinNumber = modelMap.VinNumber;
                                        existingLead.CHASSIS_NO = modelMap.CHASSIS_NO;
                                        existingLead.LEAD_TEXT = modelMap.LEAD_TEXT;
                                        existingLead.LEAD_DESC = modelMap.LEAD_DESC;
                                        existingLead.REMARK = modelMap.REMARK;

                                        result = existingLead;
                                        response.Message = $@"Lead with number {result.SAP_LEADS_NUMBER} has been found in an unallocated state and information updated successfully.";
                                        response.Status = "Success";
                                        await data.SaveChangesAsync();
                                    }
                                    else if (existingLead == null)
                                    {
                                        result = data.LEADS.Add(modelMap);
                                        response.Message = "Lead created successfully.";
                                        response.Status = "Success";
                                        await data.SaveChangesAsync();
                                    }
                                    else
                                    {
                                        result = existingLead;
                                        response.Message = $@"Lead with number {result.SAP_LEADS_NUMBER} has been found in an uneditable state. No action or information updated on this lead.";
                                        response.Status = "Failed";
                                    }

                                    if (result?.ID > 0)
                                    {
                                        response.SWP_Lead_ID = result.ID;
                                    }
                                    else
                                    {
                                        response.Message = "Failed to create lead";
                                        response.Status = "Failed";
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
