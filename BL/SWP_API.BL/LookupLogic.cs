using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.Shared.Handlers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.BL
{
    public class LookupLogic : LogicBase<LookupDto, LOOKUP> 
    {
        public async Task<LookupDto> GetByCategoryAndDescription(string category, string description)
        {
            try
            {
                var model = await Repository.SearchFirstAsync(p =>
                    p.DESCRIPTION == description
                    && p.CATEGORY == category);
                return model != null ? MapToDto(model) : null;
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
        public async Task<List<LookupDto>> GetByDealerId(int dealerId)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var dtos = new List<LookupDto>();
                    var models = await data.LOOKUPS.Where(p => p.DEALER_ID == 0 || p.DEALER_ID == dealerId)
                        .OrderByDescending(p => p.DEALER_ID)
                        .GroupBy(p => p.CODE)
                        .SelectMany(p => p)
                        .ToListAsync();
                    if (models.Any())
                    {
                        dtos.AddRange(models.Select(model => MapToDto(model)));
                    }
                    return dtos;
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
        public async Task<List<LookupDto>> GetAllByDealerIdAndCategory(int dealerId, string category, bool shouldIncludeDefault)
        {
            try
            {
                List<LOOKUP> models;
                if (shouldIncludeDefault)
                {
                    using (var data = new SWPEntities())
                    {
                        models = data.LOOKUPS.Where(x => x.CATEGORY == category && (x.DEALER_ID == 0
                        || x.DEALER_ID == dealerId) && x.ACTIVE_YN == "Y" && x.LOOKUP_DELETED_YN == "N")
                            .OrderByDescending(x => x.DEALER_ID).GroupBy(x => x.CODE).SelectMany(x => x).ToList();

                    }

                }
                else
                {

                    using (var data = new SWPEntities())
                    { 
                      models = data.LOOKUPS.Where(x => x.CATEGORY == category && x.DEALER_ID == dealerId && x.ACTIVE_YN == "Y" && x.LOOKUP_DELETED_YN == "N").ToList();
                    }
                     
                }

                if (models.Any())
                {
                    return models.Select(MapToDto).ToList();
                }

                var msg = $@"GetAllByDealerIdAndCategory zero results for DealerID: {dealerId}, Category: {category}, InclDefaults: {shouldIncludeDefault}";
                ErrorHandler.LogMessage(msg);
                return new List<LookupDto>();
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
