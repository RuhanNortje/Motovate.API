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
    public class UserLogic : LogicBase<UserDto, USER>
    {
        public async Task<UserDto> GetByUserIDandDealerID(string UserID, int DealerID)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    var user = await data.USERS.FirstOrDefaultAsync(x => x.DEALER_ID == DealerID && x.USER_ID == UserID);
                    return user != null ? MapToDto(user) : null;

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
        public async Task<UserDto> GetByHashDashIDandDealerID(string HashDashUserID, int DealerID)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    var user = await data.USERS.FirstOrDefaultAsync(x => x.DEALER_ID == DealerID && x.HD_ID == HashDashUserID);
                    return user != null ? MapToDto(user) : null;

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
        public async Task<UserDto> GetUserDetails(int ID)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    var user = await data.USERS.FirstOrDefaultAsync(x => x.ID == ID);
                    return user != null ? MapToDto(user) : null;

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
        //public async Task<UserHashDashResponse> GetUserDetails(UserHashDashRequest request)
        //{
        //    UserHashDashResponse response = new UserHashDashResponse() { Status = "Failed", Message = "Failed to retrieve users." };
        //    try
        //    {
        //        using (var data = new SWPEntities())
        //        {
        //            var users = await data.USERS.Where(x => x.HD_ID == request.HashDash_USER_ID).ToListAsync();
        //            if (users.Any())
        //            {
        //                response.Status = "Success";
        //                response.Users = users.Select(x => UserDtoMapper.MapToHashDashUser(x)).ToList();
        //            }

        //            return response;

        //        }
        //    }
        //    catch (DbEntityValidationException dbx)
        //    {
        //        var ErrorMessage = dbx.EntityValidationErrors
        //                           .SelectMany(x => x.ValidationErrors)
        //                           .Select(x => x.ErrorMessage);

        //        var fullErrorMessage = string.Join(";", ErrorMessage);

        //        var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

        //        throw new Exception(exceptionMessage);
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorHandler.LogException(ex);
        //        return response;
        //    }


        //}

        public async Task<UserDto> GetByUserID(int ID)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    var user = await data.USERS.FirstOrDefaultAsync(x => x.ID == ID);
                    return user != null ? MapToDto(user) : null;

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

        //add user if not exist
        public async Task<UserDto> CreateUser(UserDto userDto)
        { 
        
            try
            {
                using (var data = new SWPEntities())
                {
                    var user = MapToModel(userDto);
                    data.USERS.Add(user);
                    data.SaveChanges();

                    return user != null ? MapToDto(user) : null;  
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
