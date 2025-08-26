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
    public class LeadsLogic : LogicBase<LeadsDto, LEAD>
    {
        public async Task<LeadsDto> GetByLeadID(int ID)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var lead = await data.LEADS.FirstOrDefaultAsync(x => x.ID == ID);
                    return lead != null ? LeadsDtoMapper.MapModelToDto(lead) : null;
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
                    using (var titleLogic = new TitleLogic())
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

                                    TitleDto title = await titleLogic.GetByAbbreviation(modelMap.TITLE);
                                    if (title != null)
                                    {
                                        modelMap.IdTitle = title.IdTitle;
                                        modelMap.TITLE = title.Abbreviation;
                                    }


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

                                        await data.SaveChangesAsync();
                                        response.Message = "Lead created successfully.";
                                        response.Status = "Success";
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
                    using (var titleLogic = new TitleLogic())
                    using (var paramApiLogic = new ParamsAPILogic())
                    {

                        //Need to get the dealer from dealercode as well as lead category
                        DealerDto dealer = await dealerLogic.GetWithDealerCode(new DealerDto() { DEALER_CODE = request.SWP_DealerCode });
                        if (dealer == null)
                        {
                            response.Message = $@"Failed to retrieve a dealer with code {request.SWP_DealerCode}";
                        }
                        else
                        {
                            response.dealerId = dealer.DEALER_ID;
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

                                    //Check if we have a contact source
                                    if (modelMap.EMAIL_ADDRESS.IsNullOrWhitespace() && modelMap.MOBILE.IsNullOrWhitespace() && modelMap.TELW.IsNullOrWhitespace() && modelMap.TELH.IsNullOrWhitespace())
                                    {
                                        response.Message = "Lead validation failed, no contact information provided.";
                                        return response;
                                    }

                                    modelMap.LEAD_CATEGORY_ID = leadCategory.ID;
                                    modelMap.DEALER_ID = dealer.DEALER_ID;
                                    modelMap.IdLeadSource = leadSource.ID;

                                    TitleDto title = await titleLogic.GetByAbbreviation(modelMap.TITLE);
                                    if (title != null)
                                    {
                                        modelMap.IdTitle = title.IdTitle;
                                        modelMap.TITLE = title.Abbreviation;
                                    }


                                    //Validate if we already received this lead...And only in unallocated state can we update the lead information.
                                    var existingLead = await data.LEADS.FirstOrDefaultAsync(x => x.SAP_LEADS_NUMBER == modelMap.SAP_LEADS_NUMBER);
                                    var leadActivity = existingLead != null ? await data.LEAD_ACTIVITY.FirstOrDefaultAsync(x => x.LEADS_ID == existingLead.ID && (x.STATUS == "E0003" || x.STATUS == "E0008" || x.STATUS == "E0004")) : null;
                                    if (leadActivity != null)
                                    {
                                        result = existingLead;
                                        response.Message = $@"Lead with number {result.SAP_LEADS_NUMBER} has been found in an uneditable state. No action or information updated on this lead. Found activity status {leadActivity.STATUS} {leadActivity.REMARK}";
                                        response.Status = "Failed";
                                    }
                                    else
                                    {
                                        if (existingLead != null && request.statusByLeadConv == true && (request.status == "E0003" || request.status == "E0008")) //We need to update our lead to won or won by another dealer
                                        {
                                            if (request.status == "E0003")
                                            {
                                                //set lead activity and archive.
                                                existingLead.CONTACTED_YN = "Y";
                                                existingLead.DATE_CONTACTED = existingLead.DATE_CONTACTED ?? DateTime.Now;
                                                existingLead.DATE_CONTACT_CREATED = existingLead.DATE_CONTACT_CREATED ?? DateTime.Now;
                                                existingLead.KEEP_IN_VIEW_YN = "N";
                                                existingLead.ALLOCATED_YN = "Y";
                                                existingLead.REMARK += $@" Lead status set to WON(E0003) by Lead conversion program. Swp_Log_ID: {request.SWP_LOG_ID}";

                                                //lead activity
                                                LEAD_ACTIVITY leadAct = new LEAD_ACTIVITY()
                                                {
                                                    LEADS_ID = existingLead.ID,
                                                    DEALER_ID = existingLead.DEALER_ID,
                                                    CONTACT_NO = existingLead.CONTACT_NO ?? 0,
                                                    STATUS = "E0003",
                                                    REMARK = "Lead status set to WON(E0003) by Lead conversion program.",
                                                    DATEADDED = DateTime.Now,
                                                    DATETIMEPROCESS = DateTime.Now,
                                                };

                                                data.LEAD_ACTIVITY.Add(leadAct);

                                                result = existingLead;
                                            }

                                            if (request.status == "E0008")
                                            {
                                                //set lead activity and archive.
                                                existingLead.CANCELLED_BY = "Lead Conversion Program";
                                                existingLead.CANCELLED_YN = "Y";
                                                existingLead.DATE_CANCELLED = DateTime.Now;
                                                existingLead.CANCELLED_REASON = "Lost to another Dealer";
                                                existingLead.KEEP_IN_VIEW_YN = "N";
                                                existingLead.ALLOCATED_YN = "Y";
                                                existingLead.REMARK += $@" Lead status set to WON(E0008) by Lead conversion program. Swp_Log_ID: {request.SWP_LOG_ID}";

                                                //lead activity
                                                LEAD_ACTIVITY leadActCancel = new LEAD_ACTIVITY()
                                                {
                                                    LEADS_ID = existingLead.ID,
                                                    DEALER_ID = existingLead.DEALER_ID,
                                                    CONTACT_NO = existingLead.CONTACT_NO ?? 0,
                                                    STATUS = "E0004",
                                                    REMARK = "Lead status set to CANCELLED(E0004) by Lead conversion program.",
                                                    DATEADDED = DateTime.Now,
                                                    DATETIMEPROCESS = DateTime.Now,
                                                };

                                                //lead activity
                                                LEAD_ACTIVITY leadAct = new LEAD_ACTIVITY()
                                                {
                                                    LEADS_ID = existingLead.ID,
                                                    DEALER_ID = existingLead.DEALER_ID,
                                                    CONTACT_NO = existingLead.CONTACT_NO ?? 0,
                                                    STATUS = "E0008",
                                                    REMARK = "Lead status set to WON(E0008) by Lead conversion program.",
                                                    DATEADDED = DateTime.Now,
                                                    DATETIMEPROCESS = DateTime.Now,
                                                };

                                                data.LEAD_ACTIVITY.Add(leadActCancel);
                                                data.LEAD_ACTIVITY.Add(leadAct);

                                                result = existingLead;
                                            }

                                            response.Message = $@"Lead with number {result.SAP_LEADS_NUMBER} has been found and converted to WON successfully.";
                                            response.Status = "Success";
                                            await data.SaveChangesAsync();
                                        }
                                        else if (existingLead != null && (existingLead?.ALLOCATED_YN == "N" || existingLead?.ALLOCATED_YN == null))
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
                                            existingLead.LEAD_DESC = modelMap.LEAD_DESC;
                                            existingLead.REMARK = modelMap.REMARK;
                                            existingLead.SF_ID = modelMap.SF_ID;
                                            existingLead.Vehicle_Category = modelMap.Vehicle_Category;
                                            existingLead.Stock_ID = modelMap.Stock_ID;
                                            existingLead.Configuration_Code = modelMap.Configuration_Code;
                                            existingLead.IdTitle = modelMap.IdTitle;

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
                                            response.isNewLead = true;


                                            //We need to push this into lead source link as well
                                            Leads_Sources_Link leads_Sources_Link = new Leads_Sources_Link();
                                            leads_Sources_Link.Create_Date = DateTime.Now;
                                            leads_Sources_Link.IdLead = result.ID;
                                            leads_Sources_Link.IdLeadSource = (int)modelMap.IdLeadSource;

                                            data.Leads_Sources_Link.Add(leads_Sources_Link);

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
                                            response.dealerId = result.DEALER_ID;
                                        }
                                        else
                                        {
                                            response.Message = "Failed to create lead";
                                            response.Status = "Failed";
                                        }
                                    }


                                    if (response.Status == "Success")
                                    {
                                        var lstDealerApiParams = await paramApiLogic.GetAllParamsForDealer(dealer.DEALER_ID);

                                        #region (SAP reserve Vehicle)

                                        //Check if we need to reserve a vehicle in SAP
                                        var IntegratedForECommerce = lstDealerApiParams?.FirstOrDefault(x => x.CATEGORY == "ECommerce" && x.CODE == "IntegratedForECommerce")?.PARAM_VALUE == "Y" ? true : false;
                                        var EcommerceLeadCategories = lstDealerApiParams?.FirstOrDefault(x => x.CATEGORY == "ECommerce" && x.CODE == "Lead_Cat_Lookup_IDs")?.PARAM_VALUE ?? "";
                                        var reserveVehicleUrl = lstDealerApiParams?.FirstOrDefault(x => x.CATEGORY == "SAP" && x.CODE == "Reserve_Vehicle_URL");
                                        var reserveVehicle = lstDealerApiParams?.FirstOrDefault(x => x.CATEGORY == "SAP" && x.CODE == "Reserve_Vehicle")?.PARAM_VALUE == "Y" ? true : false;
                                        var sendFailedEmails = lstDealerApiParams?.FirstOrDefault(x => x.CATEGORY == "SAP" && x.CODE == "Send_Reserve_Failed_Emails")?.PARAM_VALUE == "Y" ? true : false;
                                        var reserveFailedEmails = lstDealerApiParams?.FirstOrDefault(x => x.CATEGORY == "SAP" && x.CODE == "Reserve_Failed_Emails")?.PARAM_VALUE.Split(';').ToList();

                                        if (IntegratedForECommerce)
                                        {
                                            response.EcommerceIntegrated = true;
                                            //Is this an ecommerce lead.
                                            List<int> catIds = EcommerceLeadCategories.Split('|').Select(int.Parse).ToList();
                                            if (catIds.Contains(leadCategory.ID))
                                            {
                                                //Reserve vehicle in SAP
                                                if (reserveVehicle)
                                                {
                                                    SAPSubmitter submitter = new SAPSubmitter(lstDealerApiParams.Where(x => x.CATEGORY == "SAP").ToList());
                                                    ReserveVehicleRequest reserveRequest = new ReserveVehicleRequest()
                                                    {
                                                        DealerID = dealer.DEALER_ID,
                                                        VehicleDetails = new SAP.APIClasses.VehicleDetails()
                                                        {
                                                            VIN = result.VinNumber,
                                                            ReserveFlag = SAP.APIClasses.ReserveFlag.R,
                                                            DealerCode = dealer.DEALER_CODE.ToString()
                                                        }
                                                    };

                                                    var reserveVehicleResponse = await submitter.ReserveVehicleInSAP(reserveRequest);
                                                    if (reserveVehicleResponse.IsSuccess)
                                                    {
                                                        response.Message += $@"|Vehicle reserved in SAP";
                                                        response.SuccessfullyReserved = true;
                                                    }
                                                    else
                                                    {
                                                        response.SuccessfullyReserved = false;
                                                        response.returnEmailBodyAddition = $@"|Failed to reserve vehicle in SAP - SAP Message:{reserveVehicleResponse.Message}";
                                                        response.emailAddresses = reserveFailedEmails;
                                                        response.VIN = result.VinNumber;

                                                        response.Message += $@" | Failed to reserve vehicle in SAP - SAP Message:{reserveVehicleResponse.Message} - Error Msg: {reserveVehicleResponse.FriendlyErrorMessage}";
                                                    }
                                                }
                                            }

                                        }
                                        #endregion
                                        #region(Booking Link)
                                        //Check if we need to link this lead to a booking 
                                        var sendLeadToSalesForce = (await paramApiLogic.GetDealerParamsByCategoryCode(dealer.DEALER_ID, "TestDrive", "Create_Lead_SalesForce", false))?.PARAM_VALUE == "Y" ? true : false;

                                        if (sendLeadToSalesForce)
                                        {
                                            //Is this a booking lead
                                            if (request.Lead_Description == "Test Drive Request" && request.Lead_Text.Contains("Booking for bookingID:"))
                                            {
                                                int bookingID = request.Lead_Text.Split(':')[1].ToInt();
                                                var booking = await data.VB_BOOKINGS.FirstOrDefaultAsync(x => x.ID == bookingID);

                                                if (booking != null)
                                                {
                                                    booking.LeadId = result.ID;
                                                    await data.SaveChangesAsync();

                                                    response.Message += $@"|Lead linked to booking {bookingID}";
                                                }
                                            }
                                        }
                                        #endregion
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
        public async Task<LeadsResponseHashDash> SubmitLead(LeadsRequestHashDash request)
        {
            LeadsResponseHashDash response = new LeadsResponseHashDash() { Status = "Failed", Message = "Failed to create lead.", Lead_ID = 0, Contact_ID = 0 };
            try
            {
                using (var data = new SWPEntities())
                {
                    using (var dealerLogic = new DealerLogic())
                    using (var leadCategoryLogic = new LeadCategoryLogic())
                    using (var leadSourceLogic = new LeadSourceLogic())
                    using (var userLogic = new UserLogic())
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
                                    CONTACT contact = null;
                                    var modelMap = LeadsDtoMapper.MapRequestDtoToModel(request);
                                    modelMap.LEAD_CATEGORY_ID = leadCategory.ID;
                                    modelMap.DEALER_ID = dealer.DEALER_ID;
                                    modelMap.IdLeadSource = leadSource.ID;

                                    //Validate if we already received this lead...And only in unallocated state can we update the lead information.
                                    var existingLead = await data.LEADS.FirstOrDefaultAsync(x => x.SAP_LEADS_NUMBER == modelMap.SAP_LEADS_NUMBER);
                                    if (existingLead != null)
                                    {
                                        contact = await data.CONTACTS.FirstOrDefaultAsync(x => x.DEALER_ID == existingLead.DEALER_ID && x.CONTACT_NO == existingLead.CONTACT_NO);
                                        LeadStatusEnum currentStatus = DetermineCurrentLeadStatus(existingLead);
                                        if (currentStatus < request.Lead_Status_Enum)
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

                                            //Prevents status from being downgraded
                                            switch (request.Lead_Status_Enum.ToString())
                                            {
                                                case "Allocated":
                                                    //Check if request has UserID then it means it has been allocated in HashDash
                                                    var user = await userLogic.GetByHashDashIDandDealerID(request.HD_UserID, dealer.DEALER_ID);
                                                    if (user?.ID > 0)
                                                    {
                                                        existingLead.ALLOCATED_YN = "Y";
                                                        existingLead.DATE_ALLOCATED = request.Date_Allocated ?? DateTime.Now;
                                                        existingLead.ALLOCATED_BY_FULLNAME = "SWP_API";
                                                        existingLead.USER_ID = user.USER_ID;
                                                        existingLead.IdUser = user.ID;
                                                    }
                                                    else
                                                    {
                                                        result = existingLead;
                                                        response.Message = $@"Lead with number {result.SAP_LEADS_NUMBER} has been found in an uneditable state. No action or information updated on this lead.";
                                                        response.Status = "Failed";
                                                    }
                                                    break;
                                                case "Contacted":
                                                    existingLead.CONTACTED_YN = "Y";
                                                    existingLead.DATE_CONTACTED = request.Date_Contacted ?? DateTime.Now;
                                                    break;
                                                case "Converted":
                                                    contact = CreateContactFromLead(existingLead.ID, existingLead.IdUser ?? 0);
                                                    existingLead.DATE_CONTACT_CREATED = DateTime.Now;
                                                    break;
                                                case "Cancelled":
                                                    existingLead.CANCELLED_YN = "Y";
                                                    existingLead.CANCELLED_REASON = request.Cancel_Reason;
                                                    existingLead.DATE_CANCELLED = request.Date_Cancelled ?? DateTime.Now;
                                                    break;
                                            }

                                            response.Message = $@"Lead with number {result.SAP_LEADS_NUMBER} has been found in {currentStatus} state and information and status updated successfully.";
                                            response.Status = "Success";
                                            await data.SaveChangesAsync();
                                        }
                                        else
                                        {

                                            response.Message = $@"Lead with number {result.SAP_LEADS_NUMBER} has been found in an uneditable state. No action or information updated on this lead.";
                                            response.Status = "Failed";
                                        }

                                        result = existingLead;
                                    }
                                    else if (existingLead == null)
                                    {
                                        //From the process flow if we receive a lead from hashdash we mark as contacted and send to archive
                                        modelMap.KEEP_IN_VIEW_YN = "N";
                                        modelMap.CONTACTED_YN = "Y";
                                        modelMap.DATE_CONTACTED = DateTime.Now;
                                        modelMap.REMARK += $@"|Lead auto sent to archive and marked as contacted by SWP_API";

                                        //Check if request has UserID then it means it has been allocated in HashDash
                                        var user = await userLogic.GetByHashDashIDandDealerID(request.HD_UserID, dealer.DEALER_ID);
                                        if (user?.ID > 0)
                                        {
                                            modelMap.ALLOCATED_YN = "Y";
                                            modelMap.DATE_ALLOCATED = request.Date_Allocated;
                                            modelMap.ALLOCATED_BY_FULLNAME = "SWP_API";
                                            modelMap.USER_ID = user.USER_ID;
                                            modelMap.IdUser = user.ID;

                                            response.Message = $@"Lead created successfully, archived and allocated to {user.FullNameWithUserID}";
                                            response.Status = "Success";
                                            result = data.LEADS.Add(modelMap);


                                            await data.SaveChangesAsync();

                                            //Create contact from lead
                                            contact = CreateContactFromLead(result.ID, user.ID);
                                            response.Message += $@"|Contact created successfully for lead. Contact No {contact.CONTACT_NO}";
                                        }
                                        else
                                        {
                                            response.Message = $@"Failed to create lead, user{request.HD_UserID} could not be found.";
                                        }


                                    }


                                    if (result?.ID > 0)
                                    {
                                        response.Lead_ID = result.ID;
                                        response.Contact_ID = contact?.ID ?? 0;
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

        public async Task<LeadsResponse> SubmitLead(LeadCarsRequest request)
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
                        DealerDto dealer = await dealerLogic.GetByDealerID(new DealerDto() { DEALER_ID = request.Dealer_ID });
                        if (dealer == null)
                        {
                            response.Message = $@"Failed to retrieve a dealer with ID {request.Dealer_ID}";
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
                                    modelMap.LEAD_TEXT = request.LEAD_TEXT;

                                    //Validate if we already received this lead...And only in unallocated state can we update the lead information.
                                    var existingLead = await GetAllLeadsByDealerId(dealer.DEALER_ID, request.MobileNr, request.FIRST_NAME, request.LAST_NAME);
                                    if (existingLead == null)
                                    {
                                        result = data.LEADS.Add(modelMap);

                                        await data.SaveChangesAsync();
                                    }
                                    else
                                    {
                                        response.Message = $@"Lead with number {existingLead.ID} has been found in an uneditable state. No action or information updated on this lead.";
                                        response.Status = "Failed";
                                    }

                                    if (result?.ID > 0)
                                    {
                                        response.Status = "Success";
                                        response.Message = $@"Lead with number {result.ID} has been found in an unallocated state and information updated successfully.";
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

        //check if lead exists with Lastname, Email and Mobile , if not create a new lead
        public async Task<LeadsResponse> CheckIfLeadExistsWithIDLastNameEmailMobile(LeadsRequest request)
        {
            LeadsResponse response = new LeadsResponse() { Status = "Failed", Message = "Failed to create lead.", SWP_Lead_ID = 0 };
            try
            {
                using (var categoryLogic = new LeadCategoryLogic())
                using (var data = new SWPEntities())
                {
                    var existinglead = await data.LEADS.FirstOrDefaultAsync(x => x.LAST_NAME == request.LAST_NAME && x.EMAIL_ADDRESS == request.EMAIL_ADDRESS &&
                    x.DEALER_ID == request.Dealer_ID && x.MOBILE == request.MobileNr);
                    if (existinglead != null)
                    {
                        response.Message = "Lead already exists";
                        response.Status = "Success";
                        response.SWP_Lead_ID = existinglead.ID;
                    }
                    else //we create a new lead
                    {
                        var category = await categoryLogic.GetByDealerIDAndDescription(0, request.LEAD_CategoryDescription);
                        request.Lead_Category_ID = category == null ? 0 : category.ID;

                        LEAD lEAD = new LEAD();

                        lEAD = LeadsDtoMapper.MapRequestDtoToModel(request);
                        lEAD.DATE_CREATED = DateTime.Now;
                        lEAD = data.LEADS.Add(lEAD);
                        await data.SaveChangesAsync();
                        response.Message = "Lead created successfully.";
                        response.Status = "Success";
                        response.SWP_Lead_ID = lEAD.ID;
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
                return new LeadsResponse() { Status = "Failed", Message = "Failed to create lead.", SWP_Lead_ID = 0 };
            }
        }

        public async Task<LeadsDto> GetAllLeadsByDealerId(int dealerId, string cellno, string name, string lastname)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var result = data.LEADS.Where(p =>
                     p.DEALER_ID == dealerId && p.MOBILE == cellno && p.FIRST_NAME == name && p.LAST_NAME == lastname
                     && p.DELETED_YN == "N").OrderByDescending(x => x.ID).FirstOrDefault();

                    return result != null ? MapToDto(result) : null;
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


        public async Task<LeadsResponse> AutoAllocateLeads(LeadsDto lead)
        {
            LeadsResponse response = new LeadsResponse() { Status = "Failed", Message = "Failed to allocate lead.", SWP_Lead_ID = 0 };
            try
            {
                using (var uSER_LEADS_ASSIGNLogic = new USER_LEADS_ASSIGNLogic())
                using (var userLogic = new UserLogic())
                {
                    var newused = lead.LEAD_TEXT;
                    var dealerid = lead.DEALER_ID;

                    if (lead.sent_to_Dealer != null)
                    {
                        int ID = 0;
                        if (int.TryParse(lead.sent_to_Dealer.ToString(), out ID))
                            dealerid = ID;

                    }
                    var all_userleadlist = await uSER_LEADS_ASSIGNLogic.GetAllSalereps(dealerid);

                    var userleadassign = all_userleadlist.Where(x => x.Department.ToUpper() == newused.ToUpper() && x.Assign_next == "Y").FirstOrDefault();//get lead assignee

                    if (userleadassign == null)
                        userleadassign = all_userleadlist.Where(x => x.Department == "NEW & USED" && x.Assign_next == "Y").FirstOrDefault();//get lead assignee


                    if (userleadassign.Department != "NEW & USED" && userleadassign.Department != newused.ToUpper())
                    {
                        //if no user with specified department(new/used) is found, we need to update next assignee to be one with specified department(new/used)

                        if (!await UpdateNextAssign(dealerid, userleadassign.ID, newused.ToUpper()))
                        {
                            //if no user exists in the list to be updated , save lead as unassigned
                            lead.LEAD_TEXT = lead.LEAD_TEXT + "\n" + " lead auto allocation failed";
                        }

                        userleadassign = await uSER_LEADS_ASSIGNLogic.GetNextAssignee(dealerid); //get lead assignee

                    }
                    else if (userleadassign != null)
                    {
                        var user = (await userLogic.GetByIdAsync(new GetByIdRequest<UserDto>(userleadassign.User_ID))).Item; //userLogic.GetActiveUsersByDealerId((int)userleadassign.User_ID,true);   
                        lead.ALLOCATED_YN = "Y";
                        lead.IdUser = userleadassign.User_ID;
                        lead.USER_ID = user.USER_ID;
                        lead.DATE_MODIFIED = DateTime.Now;
                        lead.DATE_ALLOCATED = DateTime.Now;
                        lead.ALLOCATED_BY_FULLNAME = "System Auto Allocate";
                        lead.ALLOCATED_BY_USERID = "Auto_Allocate";


                        if (lead.ID > 0)
                        {
                            await UpdateAsync(new UpdateRequest<LeadsDto>(lead.ID, lead));
                        }
                        else
                        {
                            await CreateAsync(new CreateRequest<LeadsDto>(lead));
                        }

                        if (all_userleadlist.Count() > 1)
                        {
                            var assign = await UpdateNextAssign(dealerid, userleadassign.ID, newused);
                        }
                    }

                    response.Message = "Lead allocated successfully.";
                    response.Status = "Success";
                    response.SWP_Lead_ID = lead.ID;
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
                return response;
            }
        }
        public async Task<bool> UpdateNextAssign(int dealerID, int userID, string department)
        {


            try
            {
                using (var uSER_LEADS_ASSIGNLogic = new USER_LEADS_ASSIGNLogic())
                {

                    var all_userleadlist = await uSER_LEADS_ASSIGNLogic.GetAllSalereps(dealerID);

                    var userleadlist = all_userleadlist.Where(x => x.Department == "NEW & USED" || x.Department.ToUpper() == department.ToUpper())
                        .OrderBy(x => x.ID);


                    #region update user lead assign
                    if (userleadlist.Any())
                    {

                        int minID = userleadlist.Select(x => x.ID).FirstOrDefault();
                        int maxID = userleadlist.Select(x => x.ID).LastOrDefault();

                        var current = all_userleadlist.Where(x => x.ID == userID).FirstOrDefault();

                        //set the first user to be assigned a lead
                        var newuser = userleadlist.Where(x => x.Assign_next == "Y").FirstOrDefault(); //first try to get user who works with both new and used

                        if (newuser == null)
                        {
                            newuser = userleadlist.Where(x => x.ID == minID).FirstOrDefault(); //if no user found who works with both new and used, get user who works with specified department(new/used)

                        }
                        else if (newuser.ID == maxID)
                        {
                            newuser = userleadlist.Where(x => x.ID == minID).FirstOrDefault();
                        }
                        else
                        {
                            newuser = userleadlist.Where(x => x.ID > newuser.ID).FirstOrDefault(); //if no user found who works with both new and used, get user who works with specified department(new/used) and is after current user in the list

                        }

                        current.Assign_next = "N";
                        await uSER_LEADS_ASSIGNLogic.UpdateAsync(new UpdateRequest<USER_LEADS_ASSIGNDto>(current.ID, current));

                        newuser.Assign_next = "Y";
                        await uSER_LEADS_ASSIGNLogic.UpdateAsync(new UpdateRequest<USER_LEADS_ASSIGNDto>(newuser.ID, newuser));


                        return true;
                    }
                    else
                    {
                        return false;

                    }
                    #endregion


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
                return false;
            }

        }


        private LeadStatusEnum DetermineCurrentLeadStatus(LEAD lead)
        {
            LeadStatusEnum status = LeadStatusEnum.Unallocated;
            if (lead?.ALLOCATED_YN == "Y")
            {
                status = LeadStatusEnum.Allocated;
            }
            if (lead?.CONTACTED_YN == "Y")
            {
                status = LeadStatusEnum.Contacted;
            }
            if (lead?.DATE_CONTACT_CREATED != null)
            {
                status = LeadStatusEnum.Converted;
            }
            if (lead?.CANCELLED_YN == "Y")
            {
                status = LeadStatusEnum.Cancelled;
            }
            return status;
        }

        public CONTACT CreateContactFromLead(int leadID, int userId)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    LEAD lead = data.LEADS.FirstOrDefault(x => x.ID == leadID);
                    CONTACT contact = MapFromLead(lead);
                    if (contact != null)
                    {
                        //Verify first if this contacts exists
                        CONTACT verifiedContact = null;

                        if (!lead.ID_NUMBER.IsNullOrWhitespace())
                        {
                            verifiedContact = data.CONTACTS.FirstOrDefault(x => x.DEALER_ID == lead.DEALER_ID && x.CONTACT_ACTIVE_YN == "Y" && x.ID_NUMBER == lead.ID_NUMBER);
                            if (verifiedContact != null)
                            {
                                return verifiedContact;
                            }
                        }

                        if (!lead.EMAIL_ADDRESS.IsNullOrWhitespace())
                        {
                            verifiedContact = data.CONTACTS.FirstOrDefault(x => x.DEALER_ID == lead.DEALER_ID && x.CONTACT_ACTIVE_YN == "Y" && x.EMAIL == lead.EMAIL_ADDRESS);
                            if (verifiedContact != null)
                            {
                                return verifiedContact;
                            }
                        }

                        if (!lead.MOBILE.IsNullOrWhitespace())
                        {
                            verifiedContact = data.CONTACTS.FirstOrDefault(x => x.DEALER_ID == lead.DEALER_ID && x.CONTACT_ACTIVE_YN == "Y" && x.MOBILE == lead.MOBILE);
                            if (verifiedContact != null)
                            {
                                return verifiedContact;
                            }
                        }

                        contact.CONTACT_ACTIVE_YN = "Y";
                        contact.IdCreatedBy = userId;
                        contact.POINTOFCONTACT_ID = data.LOOKUPS.FirstOrDefault(x => x.CODE == "COLDCALL" && x.DEALER_ID == lead.DEALER_ID)?.ID;
                        contact.ORIGIN_ID = data.LOOKUPS.FirstOrDefault(x => x.CODE == "LEAD" && x.DEALER_ID == lead.DEALER_ID)?.ID;
                        var register = data.REGISTERs.FirstOrDefault(x => x.DEALER_ID == lead.DEALER_ID && x.FLAG == "C");

                        contact.CONTACT_NO = register?.NEXT_NUMBER ?? 1;
                        register.NEXT_NUMBER++;
                        //Do gender from ID number
                        if (!string.IsNullOrWhiteSpace(lead.ID_NUMBER))
                        {
                            try
                            {
                                contact.GENDER = int.Parse(lead.ID_NUMBER.Substring(6, 4)) >= 5000 ? "M" : "F";
                            }
                            catch (Exception)
                            {
                            }
                           
                        }


                        //Do Language from Title
                        //Afrikaans titles
                        List<string> afrikaansTitles = new List<string>();
                        afrikaansTitles.Add("Mev.");
                        afrikaansTitles.Add("Mej.");
                        afrikaansTitles.Add("Mnr.");

                        //English titles
                        List<string> englishTitles = new List<string>();
                        englishTitles.Add("Mr.");
                        englishTitles.Add("Mrs.");
                        englishTitles.Add("Ms.");
                        englishTitles.Add("Miss.");

                        var TitleDesc = data.Titles.FirstOrDefault(x => x.IdTitle == lead.IdTitle)?.Abbreviation.Trim();
                        if (englishTitles.Contains(TitleDesc))
                        {
                            contact.PREF_LANGUAGE_ID = data.LOOKUPS.FirstOrDefault(x => x.CATEGORY == "Languages" && x.DESCRIPTION == "English")?.ID ?? -1;
                        }
                        else if (afrikaansTitles.Contains(TitleDesc))
                        {
                            contact.PREF_LANGUAGE_ID = data.LOOKUPS.FirstOrDefault(x => x.CATEGORY == "Languages" && x.DESCRIPTION == "Afrikaans")?.ID ?? -1;
                        }
                        contact = data.CONTACTS.Add(contact);
                        lead.CONTACT_NO = contact.CONTACT_NO;

                        data.SaveChanges();

                        return contact;
                    }
                    return null;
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
        public CONTACT MapFromLead(LEAD lead)
        {
            DateTime? parsedDate = null;
            //Begin: set date of birth from id number
            if (!string.IsNullOrWhiteSpace(lead.ID_NUMBER))
            {
                if (lead.ID_NUMBER.Length == 13)
                {
                    var dateString =
                    $@"{((lead.ID_NUMBER.Substring(0, 2).ToInt() < 30 ? "20" : "19") + lead.ID_NUMBER.Substring(0, 2))}/{lead.ID_NUMBER.Substring(2, 2)}/{lead.ID_NUMBER.Substring(4, 2)}";
                    var canParse = DateTime.TryParseExact(dateString, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var TestedDate);
                    if (canParse)
                    {
                        parsedDate = TestedDate;
                    }
                }
            }

            return new CONTACT
            {
                //ID = lead.ID,
                DEALER_ID = lead.DEALER_ID,
                //CONTACT_NO = lead.CONTACT_NO,
                //COMPANY_NO = lead.COMPANY_NO,
                TITLE = lead.TITLE?.Trim(),
                FIRST_NAME = lead.FIRST_NAME,
                INITIALS = lead.FIRST_NAME?.FirstOrDefault().ToString(),
                LAST_NAME = lead.LAST_NAME,
                //SALUTATION = lead.SALUTATION,
                EMAIL = lead.EMAIL_ADDRESS,
                TELH_CODE = lead.TELH_CODE,
                TELH = lead.TELH,
                TELW_CODE = lead.TELW_CODE,
                TELW = lead.TELW,
                MOBILE = lead.MOBILE,
                //PREF_PHONE = lead.PREF_PHONE,
                FAX_CODE = lead.FAX_CODE,
                FAX = lead.FAX,
                ID_TYPE = "IL",
                ID_NUMBER = lead.ID_NUMBER,
                IsLicenseCardScanned = false,
                //DEALER_CUSTOMER_NO = lead.DEALER_CUSTOMER_NO,
                //WHOLESALER_CUSTOMER_NO = lead.WHOLESALER_CUSTOMER_NO,
                //OPPORTUNITY_ID = lead.OPPORTUNITY_ID,
                //TEMPERATURE = lead.TEMPERATURE,
                //CLIENT_DRIVER_STATUS = lead.CLIENT_DRIVER_STATUS,
                //POSTAL_ADDRESS_1 = lead.POSTAL_ADDRESS_1,
                //POSTAL_ADDRESS_2 = lead.POSTAL_ADDRESS_2,
                //POSTAL_SUBURB = lead.POSTAL_SUBURB,
                //POSTAL_CODE = lead.POSTAL_CODE,
                //STREET_ADDRESS_1 = lead.STREET_ADDRESS_1,
                //STREET_ADDRESS_2 = lead.STREET_ADDRESS_2,
                //SUBURB = lead.SUBURB,
                //CITY = lead.CITY,
                //STATE = lead.STATE,
                //STREET_CODE = lead.STREET_CODE,
                //COUNTRY = lead.COUNTRY,
                //DRIVERS_LIC_NO = lead.DRIVERS_LIC_NO,
                //DRIVERS_LIC_EXPIRY = lead.DRIVERS_LIC_EXPIRY,
                //BIRTHDATE = lead.BIRTHDATE,
                //SPOUSE_BIRTHDATE = lead.SPOUSE_BIRTHDATE,
                //WEDDING_DATE = lead.WEDDING_DATE,
                //NO_OF_KIDS = lead.NO_OF_KIDS,
                //ANNUAL_INCOME = lead.ANNUAL_INCOME,
                //PARTNER_TITLE = lead.PARTNER_TITLE,
                //PARTNER_FIRST_NAME = lead.PARTNER_FIRST_NAME,
                //PARTNER_LAST_NAME = lead.PARTNER_LAST_NAME,
                //SECRETARY_TITLE = lead.SECRETARY_TITLE,
                //SECRETARY_FIRST_NAME = lead.SECRETARY_FIRST_NAME,
                //SECRETARY_LAST_NAME = lead.SECRETARY_LAST_NAME,
                //SECRETARY_EMAIL = lead.SECRETARY_EMAIL,
                //CUSTOMER_STATUS_ID = lead.CUSTOMER_STATUS_ID,
                //FOLLOWUP_OCCURENCE_ID = lead.FOLLOWUP_OCCURENCE_ID,
                //PREF_LANGUAGE_ID = lead.PREF_LANGUAGE_ID,
                //FAMILY_ID = lead.FAMILY_ID,
                //RELIGION_ID = lead.RELIGION_ID,
                //PROFESSION_ID = lead.PROFESSION_ID,
                //VEHICLE_PARK_ID = lead.VEHICLE_PARK_ID,
                //ORIGIN_ID = lead.ORIGIN_ID,
                //BCAW_ID = lead.BCAW_ID,
                //FAV_MAGAZINE_ID = lead.FAV_MAGAZINE_ID,
                //USERDEF_STR1 = lead.USERDEF_STR1,
                //USERDEF_STR2 = lead.USERDEF_STR2,
                //USERDEF_STR3 = lead.USERDEF_STR3,
                //USERDEF_NUM1 = lead.USERDEF_NUM1,
                //USERDEF_NUM2 = lead.USERDEF_NUM2,
                //USERDEF_NUM3 = lead.USERDEF_NUM3,
                //USERDEF_MONEY1 = lead.USERDEF_MONEY1,
                //USERDEF_MONEY2 = lead.USERDEF_MONEY2,
                //USERDEF_MONEY3 = lead.USERDEF_MONEY3,
                //USERDEF_DATE1 = lead.USERDEF_DATE1,
                //USERDEF_DATE2 = lead.USERDEF_DATE2,
                //USERDEF_DATE3 = lead.USERDEF_DATE3,
                //U_TITLE = lead.U_TITLE,
                //U_FIRST_NAME = lead.U_FIRST_NAME,
                //U_LAST_NAME = lead.U_LAST_NAME,
                //U_TOWN = lead.U_TOWN,
                PLAN_FOLLOW_UPS_YN = "Y",
                DATE_CREATED = lead.DATE_CREATED,
                CREATED_BY = lead.USER_ID,
                DATE_MODIFIED = DateTime.Now,
                MODIFIED_BY = lead.USER_ID,
                //DATE_OF_LAST_PURCHASE = lead.DATE_OF_LAST_PURCHASE,
                //DATE_OF_MOST_RECENT_TASK = lead.DATE_OF_MOST_RECENT_TASK,
                OPEN_PROSPECT_YN = "Y",
                //DATE_PROSPECT_GRABBED = lead.DATE_PROSPECT_GRABBED,
                //GRABBED_BY = lead.GRABBED_BY,
                CONTACT_ACTIVE_YN = "Y",
                //DATE_DELETED = lead.DATE_DELETED,
                //DELETED_BY = lead.DELETED_BY,
                REMARK = $@"{lead.LEAD_TEXT} {Environment.NewLine} {lead.LEAD_DESC} {Environment.NewLine} Lead notes are available under notes.",
                //ALLOWED_IN_DB_YN = lead.ALLOWED_IN_DB_YN,
                USE_CAMPAIGNS_YN = "Y",
                //KYC_VERIFICATION_YN = lead.KYC_VERIFICATION_YN,
                //KYC_TYPE = lead.KYC_TYPE,
                //KYC_DATE = lead.KYC_DATE,
                //MAIDEN_NAME = lead.MAIDEN_NAME,
                //INTERNET_ACCESS = lead.INTERNET_ACCESS,
                //GENDER = lead.GENDER,
                //HOBBY = lead.HOBBY,
                //FUTURE_COM_YN = lead.FUTURE_COM_YN,
                //DRIVER_YN = lead.DRIVER_YN,
                //OWNER_CONTACT_NO = lead.OWNER_CONTACT_NO,
                //POSTAL_POBOX_YN = lead.POSTAL_POBOX_YN,
                //EMPLOYER = lead.EMPLOYER,
                //PROPERCASE = lead.PROPERCASE,
                //MAIN_FLEET_CONTACT = lead.MAIN_FLEET_CONTACT,
                //SALES_CYCLE = lead.SALES_CYCLE,
                LEAD_ID = lead.ID,
                //POINTOFCONTACT_ID = lead.POINTOFCONTACT_ID,
                //EMAIL2 = lead.EMAIL2,
                ORIGIN_EXTRA_INFO = lead.LEAD_DESC,
                //AUTOHUB_EXPORT_CONTACT_NUMBER = lead.AUTOHUB_EXPORT_CONTACT_NUMBER,
                //AUTOHUB_EXPORT_DATE = lead.AUTOHUB_EXPORT_DATE,
                //DATE_VALIDATED = lead.DATE_VALIDATED,
                //DEACTIVATED = lead.DEACTIVATED,
                //DEACTIVATED_CODE = lead.DEACTIVATED_CODE,
                //DEAL_OFF_COMMENT = lead.DEAL_OFF_COMMENT,
                //DEAL_OFF_YN = lead.DEAL_OFF_YN,
                //DRIVERS_LIC_CODE = lead.DRIVERS_LIC_CODE,
                EMAIL_ADDRESS_VALID_YN = "Y",
                ////EMAIL3 = lead.EMAIL3,
                //EXCLUDE_PHONE = lead.EXCLUDE_PHONE,
                //EXCLUDE_SMS_YN = lead.EXCLUDE_SMS_YN,
                EXTRA_ORIGIN_INFO = lead.LEAD_DESC,
                HAS_EMAIL = string.IsNullOrWhiteSpace(lead.EMAIL_ADDRESS) ? "N" : "Y",
                ID_NUMBER_VALID_YN = "Y",
                //ISA_STATUS = lead.ISA_STATUS,
                //LAST_DEAL_OFF_DATE = lead.LAST_DEAL_OFF_DATE,
                //MAILABLE = lead.MAILABLE,
                MOBILE_CODE = lead.MOBILE_CODE,
                //MOBILE_CODE2 = lead.MOBILE_CODE2,
                //MOBILE_CODE3 = lead.MOBILE_CODE3,
                //MOBILE2 = lead.MOBILE2,
                //MOBILE3 = lead.MOBILE3,
                //NATIONALITY_ID = lead.NATIONALITY_ID,
                //NOSHOW = lead.NOSHOW,
                //POSITION_ID = lead.POSITION_ID,
                //POSTAL_ADDRESS_SAME_PHYS = lead.POSTAL_ADDRESS_SAME_PHYS,
                //POSTAL_ADDRESS_VALID_YN = lead.POSTAL_ADDRESS_VALID_YN,
                //POSTAL_TYPE = lead.POSTAL_TYPE,
                //SALES_EXEC = lead.SALES_EXEC,
                //STREET_ADDRESS_VALID_YN = lead.STREET_ADDRESS_VALID_YN,
                //WORK_ADDRESS_1 = lead.WORK_ADDRESS_1,
                //WORK_ADDRESS_2 = lead.WORK_ADDRESS_2,
                //WORK_ADDRESS_SAME_PHYS = lead.WORK_ADDRESS_SAME_PHYS,
                //WORK_CITY = lead.WORK_CITY,
                //WORK_CODE = lead.WORK_CODE,
                //WORK_COUNTRY = lead.WORK_COUNTRY,
                //WORK_STATE = lead.WORK_STATE,
                //WORK_SUBURB = lead.WORK_SUBURB,
                IdTitle = lead.IdTitle,
                BIRTHDATE = parsedDate
            };
        }
    }
}
