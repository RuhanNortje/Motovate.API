using SWP_API.DAL;
using SWP_API.Shared.Handlers;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.BL
{
    public static class AuthenticationLogic
    {
        public static int IsAuthorized(string username, string password)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var model = data.INTEGRATION_CLIENTS.Where(x => x.INTEGRATION_USERNAME == username && x.INTEGRATION_PASSWORD == password).FirstOrDefault();

                    return model != null ? model.ID : 0;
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
                return 0;
            }
        }

        public static INTEGRATION_CLIENTS GetIntegrationClient(int IntegrationID)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var model = data.INTEGRATION_CLIENTS.Where(x => x.INTEGRATION_ID == IntegrationID).FirstOrDefault();

                    return model;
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
