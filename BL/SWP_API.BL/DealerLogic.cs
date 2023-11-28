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
        public async Task<DealerDto> GetByDealerCode(int dealerCode)
        {
            try
            {
               using (var data = new SWPEntities())
                {
                    var dealer = await data.DEALERS.FirstOrDefaultAsync(x => x.DEALER_CODE == dealerCode);
                    return dealer != null ? MapToDto(dealer) : null;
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

        public async Task<DealerResponse> GetDealers()
        {
            var response = new DealerResponse();
            try
            {
                var dealerOjct = new List<DealerResponseObject>();
                var dtos = new List<DEALER>();
                var dealerIDS = new List<int>();

                using (var parameterLogic = new ParameterLogic())
                using (var data = new SWPEntities())
                {
                    var dealer = await parameterLogic.GetAllByCategoryONLY("SYSTEM", "USE_FULL_VEHICLE_BOOKING_MODULE");

                    if(dealer.Any())
                    {
                        dealerIDS = dealer.Select(x => x.DEALER_ID).ToList();
                    }
                    dtos = await (from m in data.DEALERS where dealerIDS.Contains(m.DEALER_ID) select m).ToListAsync();

                    foreach (var item in dtos)
                    {
                        DealerResponseObject dealerResponseObject = new DealerResponseObject();

                        dealerResponseObject.dealerID = item.DEALER_ID;
                        dealerResponseObject.dealerCode = item.DEALER_CODE;
                        dealerResponseObject.dealerName = item.DEALER_NAME;
                        dealerResponseObject.TEL1_CODE = item.TEL1_CODE;
                        dealerResponseObject.TEL1_NUMBER = item.TEL1_NUMBER;
                        dealerResponseObject.BRAND = item.BRAND;
                        dealerResponseObject.PHYS_CITY = item.PHYS_CITY;
                        dealerResponseObject.PHYS_PROVINCE = item.PHYS_PROVINCE;

                        dealerOjct.Add(dealerResponseObject);
                    }

                }
                response.Status = "Success";
                response.Dealer = dealerOjct.Any() ? dealerOjct : null;
                response.Message = dtos.Any() ? "Dealers were found" : "No dealers found";
                return response;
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
                response.Status = "Failed";
                response.Dealer =  null;
                response.Message = "";
                return response;
            }   

        }

        public List<DealerGroupsDto> GetDealerGroups(int DealerID)
        {
            try
            {
                DealerGroupsDtoMapper Mapper = new DealerGroupsDtoMapper();
                List<DealerGroupsDto> lst = new List<DealerGroupsDto>();
                using (var data = new SWPEntities())
                {
                    int ParentID = data.DEALER_GROUPS.Where(x => x.DEALER_ID == DealerID).Select(x => x.PARENT_ID).FirstOrDefault();
                    if (ParentID > 0)
                    {
                        var result = (from d in data.DEALERS
                                      join dg in data.DEALER_GROUPS on d.DEALER_ID equals dg.DEALER_ID
                                      where dg.PARENT_ID == ParentID && dg.DEALER_ID != DealerID
                                      select new { dg, d.DEALER_CODE }).ToList();

                        if (result.Any())
                        {
                            foreach (var item in result)
                            {
                                lst.Add(Mapper.MapToDto(item.dg, item.DEALER_CODE));
                            }
                        }
                    }

                    return lst != null ? lst : null;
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

    }
}
