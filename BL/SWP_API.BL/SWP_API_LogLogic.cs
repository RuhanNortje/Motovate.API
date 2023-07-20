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
    public class SWP_API_LogLogic : LogicBase<SWP_API_LogDto, SWP_API_Logs>
    {
        public async Task<SWP_API_LogDto> LogRequest(SWP_API_LogDto request)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    SWP_API_LogDto returnData = new SWP_API_LogDto();
                    var modelMap = MapToModel(request);

                    //var UserBrandsLogic = new LogicBase<User_BrandsDto, User_Brands>();
                    //foreach (var userBrand in request.User_Brands)
                    //{
                    //    modelMap.User_Brands.Add(UserBrandsLogic.MapToModel(userBrand));
                    //}

                    //var UserPermissionLogic = new LogicBase<User_PermissionsDto, User_Permissions>();
                    //foreach (var userPermission in request.User_Permissions)
                    //{
                    //    modelMap.User_Permissions.Add(UserPermissionLogic.MapToModel(userPermission));
                    //}

                    if (request.ID <= 0)
                    {
                        //create
                        var result = data.SWP_API_Logs.Add(modelMap);
                        await data.SaveChangesAsync();
                        if (result?.ID > 0)
                        {
                            returnData = MapToDto(result);
                        }
                    }
                    else
                    {
                        //Update
                        var target = await data.SWP_API_Logs.FirstOrDefaultAsync(x => x.ID == modelMap.ID);
                        DataHandlerBase<SWP_API_Logs> dataHandler = new DataHandlerBase<SWP_API_Logs>();
                        if (await dataHandler.UpdateIfDifferent(target, modelMap))
                        {
                            returnData = MapToDto(modelMap);
                        }

                        //Now update the foreign tables
                        ////User brands
                        //var brandsToDelete = await data.User_Brands.Where(x => x.userID == modelMap.ID).ToListAsync();
                        //var deletedUserBrands = data.User_Brands.RemoveRange(brandsToDelete);
                        //await data.SaveChangesAsync();

                        ////User Permissions
                        //var permissionsToDelete = await data.User_Permissions.Where(x => x.userID == modelMap.ID).ToListAsync();
                        //var deletedUserPermissions = data.User_Permissions.RemoveRange(permissionsToDelete);
                        //await data.SaveChangesAsync();

                        ////create the foreign objects again
                        //data.User_Brands.AddRange(modelMap.User_Brands);
                        //data.User_Permissions.AddRange(modelMap.User_Permissions);
                        await data.SaveChangesAsync();
                    }

                    return returnData;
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
