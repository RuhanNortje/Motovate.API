using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.Shared.Handlers;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.BL
{
    public class USER_LEADS_ASSIGNLogic : LogicBase<USER_LEADS_ASSIGNDto, USER_LEADS_ASSIGN>
    {
        public async Task<USER_LEADS_ASSIGNDto> GetNextAssignee(int dealerID)
        {
            USER_LEADS_ASSIGNDto uSER_LEADS_ASSIGNDto = new USER_LEADS_ASSIGNDto();
            USER_LEADS_ASSIGNDtoMapper Mapper = new USER_LEADS_ASSIGNDtoMapper();

            try
            {
                using (var data = new SWPEntities())
                {
                    var usl = (from userleadsassgn in data.USER_LEADS_ASSIGN
                               where userleadsassgn.Assign_next == "Y" && userleadsassgn.Dealer_ID == dealerID
                               // && userleadsassgn.Department == department || userleadsassgn.Department == "NEW & USED"
                               select userleadsassgn).FirstOrDefault();


                    uSER_LEADS_ASSIGNDto = (Mapper.MapToDto(usl));

                }

                //var result = Repository.SearchFirst(x => x.Dealer_ID == dealerID && x.Assign_next == "Y");

                return uSER_LEADS_ASSIGNDto != null ? uSER_LEADS_ASSIGNDto : null;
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

        public async Task<List<USER_LEADS_ASSIGNDto>> GetAllSalereps(int dealerID)
        {
            List<USER_LEADS_ASSIGNDto> results = new List<USER_LEADS_ASSIGNDto>();

            try
            {
                var dtos = new List<USER_LEADS_ASSIGNDto>();
                USER_LEADS_ASSIGNDtoMapper Mapper = new USER_LEADS_ASSIGNDtoMapper();

                using (var data = new SWPEntities())
                {
                    var result = (from userleadsassgn in data.USER_LEADS_ASSIGN
                                  join usrs in data.USERS on userleadsassgn.User_ID equals usrs.ID
                                  where usrs.ACTIVE_YN == "Y" && usrs.DELETED_YN == "N"
                                  && userleadsassgn.Dealer_ID == dealerID
                                  select userleadsassgn).ToList();

                    foreach (var item in result)
                    {
                        dtos.Add(Mapper.MapToDto(item));
                    }
                }

                return dtos;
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
