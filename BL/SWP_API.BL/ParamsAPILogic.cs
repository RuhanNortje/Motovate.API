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
    public class ParamsAPILogic : LogicBase<ParamsApiDto, PARAMS_API>
    {
        public async Task<List<ParamsApiDto>> GetAllParamsForDealerByCategory(int DealerID, string Category, bool searchDefault = true)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    List<PARAMS_API> apiResult = new List<PARAMS_API>();
                    if (searchDefault)
                    {
                        List<PARAMS_API> apiResultFiltered = new List<PARAMS_API>();
                        apiResult = await data.PARAMS_API.Where(x => (x.DEALER_ID == 0 || x.DEALER_ID == DealerID) && x.CATEGORY == Category).OrderByDescending(x => x.DEALER_ID).ToListAsync();
                        if (apiResult?.Any() == true)
                        {
                            foreach (var res in apiResult)
                            {
                                if (apiResultFiltered.FirstOrDefault(x => x.CODE == res.CODE) == null)
                                {
                                    apiResultFiltered.Add(res);
                                }
                            }
                            apiResult = apiResultFiltered;
                        }
                    }
                    else
                    {
                        apiResult = await data.PARAMS_API.Where(x => x.DEALER_ID == DealerID && x.CATEGORY == Category).ToListAsync();
                    }
                    return apiResult.Any() ? apiResult.Select(x => MapToDto(x)).ToList() : null;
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
        public async Task<List<ParamsApiDto>> GetAllParamsForDealer(int DealerID)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    List<PARAMS_API> apiResult = new List<PARAMS_API>();
                    apiResult = await data.PARAMS_API.Where(x => x.DEALER_ID == DealerID).ToListAsync();

                    return apiResult.Any() ? apiResult.Select(x => MapToDto(x)).ToList() : null;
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

        public async Task<ParamsApiDto> GetDealerParamsByCategoryCode(int DealerID, string Category, string code, bool searchDefault = true)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    PARAMS_API apiResult = new PARAMS_API();
                    if (searchDefault)
                    {
                        apiResult = await data.PARAMS_API.FirstOrDefaultAsync(x => (x.DEALER_ID == 0 || x.DEALER_ID == DealerID) && x.CATEGORY == Category && x.CODE == code);
                        return apiResult != null ? MapToDto(apiResult) : null;
                    }
                    else
                    {
                        apiResult = await data.PARAMS_API.FirstOrDefaultAsync(x => x.DEALER_ID == DealerID && x.CATEGORY == Category);

                        return apiResult != null ? MapToDto(apiResult) : null;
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
                return null;
            }


        }
    }
}
