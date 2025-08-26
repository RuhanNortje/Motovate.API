using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.Shared.Enums;
using SWP_API.Shared.Extensions;
using SWP_API.Shared.Handlers;
using SWP_API.Shared.Utilities;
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
        public async Task<List<UserDto>> GetAllNotificationUsersByDealerId(int DealerID)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var user = await data.USERS.Where(x => x.DEALER_ID == DealerID && x.ACTIVE_YN == "Y" && x.EMAIL_ADDRESS.Length > 0).ToListAsync();
                    return user.Any() == true ? user.Select(x => MapToDto(x)).ToList() : null;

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
        public async Task<UserDto> GetFirstUserForDealerWithRole(int DealerID, UserDto.UserRolesEnum roleEnum)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var roleDesc = roleEnum.Description();
                    var user = await data.USERS.FirstOrDefaultAsync(x => x.DEALER_ID == DealerID && x.ROLE_CODE == roleDesc && x.ACTIVE_YN == "Y");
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
        public UserDto SetUserPropertiesFromRole(UserDto userDto)
        {
            switch (userDto.ROLE_CODE)
            {
                case "SALEXE":
                    userDto.SALES_EXEC_YN = "Y";
                    break;
                case "SALMAN":
                    userDto.SALES_MANAGER_YN = "Y";
                    break;
                case "DEAPRI":
                    userDto.DP_YN = "Y";
                    break;
                case "STOCON":
                    userDto.STOCK_CONTROLLER_YN = "Y";
                    break;
                default:
                    userDto.DP_YN = "Y";
                    break;
            }

            return userDto;
        }
        //MyEnum myEnum = (TitleEnums)user.IdTitle;

        //MyEnum myEnum = (TitleEnums)Enum.Parse(typeof(TitleEnums), user.TITLE);
        #region (HashDash Users)
        public async Task<HashDashUserResponse> UpdateHashDashUser(HashDashUserDto request)
        {
            HashDashUserResponse response = new HashDashUserResponse() { IsSuccess = false, FriendlyErrorMessage = "Failed to retrieve user with supplied details." };
            try
            {
                using (var data = new SWPEntities())
                {
                    USER userToUpdate = null;
                    var dealer = await data.DEALERS.FirstOrDefaultAsync(x => x.DEALER_CODE == request.Dealer_Code);
                    //First check the HD_ID and if we don't find that then search by USER_ID and DealerID
                    userToUpdate = await data.USERS.FirstOrDefaultAsync(x => x.HD_ID == request.HD_User_ID);
                    if (userToUpdate != null)
                    {
                        userToUpdate.FIRST_NAME = request.FIRST_NAME;
                        userToUpdate.LAST_NAME = request.LAST_NAME;
                        userToUpdate.EMAIL_ADDRESS = request.EMAIL_ADDRESS;
                        userToUpdate.CELLPHONE = request.CELLPHONE;

                        await data.SaveChangesAsync();

                        response = MapUSERtoHashDashUserResponse(userToUpdate, dealer);
                        response.SuccessMessage = "Successfully found user via HD_ID and updated information";
                    }
                    else
                    { 
                        userToUpdate = await data.USERS.FirstOrDefaultAsync(x => x.USER_ID == request.USER_ID && x.DEALER_ID == dealer.DEALER_ID);
                        if (userToUpdate != null)
                        {
                            userToUpdate.FIRST_NAME = request.FIRST_NAME;
                            userToUpdate.LAST_NAME = request.LAST_NAME;
                            userToUpdate.EMAIL_ADDRESS = request.EMAIL_ADDRESS;
                            userToUpdate.CELLPHONE = request.CELLPHONE;
                            userToUpdate.HD_ID = request.HD_User_ID;

                            await data.SaveChangesAsync();

                            response = MapUSERtoHashDashUserResponse(userToUpdate, dealer);
                            response.SuccessMessage = "Successfully found user via userID and dealerCode and updated information";
                        }
                     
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
                response.FriendlyErrorMessage = $@"Error occured: {exceptionMessage}";
                return response;
                throw new Exception(exceptionMessage);

            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                response.FriendlyErrorMessage = $@"Error occured: {ex.Message} - {ex.InnerException}";
                return response;
            }
        }
        public async Task<HashDashUserResponse> SubmitHashDashUser(HashDashUserDto request)
        {
            HashDashUserResponse response = new HashDashUserResponse() { IsSuccess = false, FriendlyErrorMessage = "Failed to create user." };
            try
            {
                using(var titleLogic = new TitleLogic())
                using (var data = new SWPEntities())
                {
                    var title = await titleLogic.GetByAbbreviation($@"{request.TITLE}.");
                    var dealer = await data.DEALERS.FirstOrDefaultAsync(x => x.DEALER_CODE == request.Dealer_Code);
                    //First check the HD_ID and if we don't find that then search by USER_ID and DealerID
                    var user = await data.USERS.FirstOrDefaultAsync(x => x.HD_ID == request.HD_User_ID);
                    if (user != null)
                    {
                        response = MapUSERtoHashDashUserResponse(user, dealer);
                        response.SuccessMessage = "Successfully found user via HD_ID";
                    }
                    else
                    {

                        var userFromUserID = await data.USERS.FirstOrDefaultAsync(x => x.USER_ID == request.USER_ID && x.DEALER_ID == dealer.DEALER_ID);
                        if (userFromUserID != null)
                        {
                            response = MapUSERtoHashDashUserResponse(userFromUserID, dealer);
                            response.SuccessMessage = "Successfully found user via userID and dealerCode";
                        }
                        else
                        {
                            //Try and create the user if not found
                            var userDto = new UserDto()
                            {
                                DEALER_ID = dealer.DEALER_ID,
                                USER_ID = request.USER_ID,
                                TITLE = $@"{request.TITLE}.",
                                FIRST_NAME = request.FIRST_NAME,
                                LAST_NAME = request.LAST_NAME,
                                CELLPHONE = request.CELLPHONE,
                                EMAIL_ADDRESS = request.EMAIL_ADDRESS,
                                IDNUMBER = request.IDNUMBER,
                                HD_ID = request.HD_User_ID,
                                ROLE_CODE = $@"{request.UserRole}",
                                DELETED_YN = "N",
                                ACTIVE_YN = "Y",
                                LAST_CHANGE = DateTime.Now,
                                LAST_CHANGE_BY = "MOTM_API",
                                DEPARTMENT = $@"{request.Department}",
                                MASTER_USER_YN = "N",
                                SALES_MANAGER_YN = "N",
                                SALES_EXEC_YN = "N",
                                STOCK_CONTROLLER_YN = "N",
                                REMINDERS_YN = "N",
                                DP_YN = "N",
                                PASSWORD = PasswordGenerator.GenerateRandomPassword(6),
                                IdTitle = title.IdTitle,
                            };

                            SetUserPropertiesFromRole(userDto);

                            var userToCreate = MapToModel(userDto);
                            data.USERS.Add(userToCreate);
                            data.SaveChanges();
                            response = MapUSERtoHashDashUserResponse(userToCreate, dealer);
                            response.SuccessMessage = "Successfully created user via userID and dealerCode";


                        }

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
                response.FriendlyErrorMessage = $@"Error occured: {exceptionMessage}";
                return response;
                throw new Exception(exceptionMessage);

            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                response.FriendlyErrorMessage = $@"Error occured: {ex.Message} - {ex.InnerException}";
                return response;
            }
        }
        public async Task<HashDashUserResponse> GetUserDetails(HashDashUserRequest request)
        {
            HashDashUserResponse response = new HashDashUserResponse() { IsSuccess = false, FriendlyErrorMessage = "Failed to retrieve users." };
            try
            {
                using (var data = new SWPEntities())
                {
                    //First check the HD_ID and if we don't find that then search by USER_ID and DealerID
                    var user = await data.USERS.FirstOrDefaultAsync(x => x.HD_ID == request.HashDash_USER_ID);
                    if (user != null)
                    {
                        var dealer = await data.DEALERS.FirstOrDefaultAsync(x => x.DEALER_ID == user.DEALER_ID);
                        response = MapUSERtoHashDashUserResponse(user, dealer);
                        response.SuccessMessage = "Successfully found user via HD_ID";
                    }
                    else
                    {
                        var dealer = await data.DEALERS.FirstOrDefaultAsync(x => x.DEALER_CODE == request.SWP_DealerCode);
                        var userFromUserID = await data.USERS.FirstOrDefaultAsync(x => x.USER_ID == request.SWP_USER_ID && x.DEALER_ID == dealer.DEALER_ID);
                        if (userFromUserID != null)
                        {
                            response = MapUSERtoHashDashUserResponse(userFromUserID, dealer);
                            response.SuccessMessage = "Successfully found user via userID and dealerCode";
                        }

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
                response.FriendlyErrorMessage = $@"Error occured: {exceptionMessage}";
                return response;
                throw new Exception(exceptionMessage);

            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                response.FriendlyErrorMessage = $@"Error occured: {ex.Message} - {ex.InnerException}";
                return response;
            }


        }
        private HashDashUserResponse MapUSERtoHashDashUserResponse(USER user, DEALER dealer)
        {
            return new HashDashUserResponse()
            {
                IsSuccess = true,
                TITLE = (TitleEnums)user.IdTitle,
                FIRST_NAME = user.FIRST_NAME,
                LAST_NAME = user.LAST_NAME,
                EMAIL_ADDRESS = user.EMAIL_ADDRESS,
                CELLPHONE = user.CELLPHONE,
                ACTIVE_YN = user.ACTIVE_YN,
                Department = (UserDepartment)Enum.Parse(typeof(UserDepartment), user.DEPARTMENT),
                DEALER_CODE = dealer.DEALER_CODE.ToString(),
                DEALER_NAME = dealer.DEALER_NAME,
                IDNUMBER = user.IDNUMBER,
                USER_ID = user.USER_ID,
                UserRole = (UserRoles)Enum.Parse(typeof(UserRoles), user.ROLE_CODE),
                SWP_ID = user.ID,
                HD_User_ID = user.HD_ID
            };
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
        #endregion
        public async Task<UserResponse> GetUserDetails(UserRequest request)
        {
            UserResponse response = new UserResponse() { IsSuccess = false, FriendlyErrorMessage = "Failed to retrieve users." };
            try
            {
                using (var data = new SWPEntities())
                {

                    var dealer = await data.DEALERS.FirstOrDefaultAsync(x => x.DEALER_CODE == request.SWP_DealerCode);
                    var user = await data.USERS.FirstOrDefaultAsync(x => x.USER_ID == request.SWP_USER_ID && x.DEALER_ID == dealer.DEALER_ID);
                    if (user != null)
                    {
                        response = new UserResponse()
                        {
                            IsSuccess = true,
                            TITLE = (TitleEnums)user.IdTitle,
                            FIRST_NAME = user.FIRST_NAME,
                            LAST_NAME = user.LAST_NAME,
                            EMAIL_ADDRESS = user.EMAIL_ADDRESS,
                            CELLPHONE = user.CELLPHONE,
                            ACTIVE_YN = user.ACTIVE_YN,
                            Department = (UserDepartment)Enum.Parse(typeof(UserDepartment), user.DEPARTMENT.ToUpper()),
                            DEALER_CODE = dealer.DEALER_CODE.ToString(),
                            DEALER_NAME = dealer.DEALER_NAME,
                            IDNUMBER = user.IDNUMBER,
                            USER_ID = user.USER_ID,
                            UserRole = (UserRoles)Enum.Parse(typeof(UserRoles), user.ROLE_CODE),
                            SWP_ID = user.ID
                        };
                        response.SuccessMessage = "Successfully found user via userID and dealerCode";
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
                response.FriendlyErrorMessage = $@"Error occured: {exceptionMessage}";
                return response;
                throw new Exception(exceptionMessage);

            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                response.FriendlyErrorMessage = $@"Error occured: {ex.Message} - {ex.InnerException}";
                return response;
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

        public async Task<UserDto> GetSalesRep(int dealerID, string code)
        {
            UserDto userDto = new UserDto();

            try
            {
                using (var data = new SWPEntities())
                {
                    // Fetch users matching the specified conditions
                    var users = await data.USERS
                        .Where(x => x.DEALER_ID == dealerID && x.ROLE_CODE == code && x.ACTIVE_YN == "Y" && x.DELETED_YN == "N"
                        && x.EMAIL_ADDRESS != "" && x.EMAIL_ADDRESS != null)
                        .ToListAsync();

                    // Check if there are users in the result
                    if (users.Any())
                    {
                        // Create a Random instance
                        Random random = new Random();

                        // Get a random index within the count of users
                        int randomIndex = random.Next(0, users.Count);

                        var randomUser = users[randomIndex];


                        // Select the user at the random index
                        userDto = randomUser != null ? MapToDto(randomUser) : null;
                    }
                     
                }

                return userDto;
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
