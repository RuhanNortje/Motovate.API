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
    public class RefreshTokenLogic : LogicBase<RefreshTokenDto, RefreshToken>
    {


        public async Task<RefreshTokenDto> GetRefreshTokenByUNameClientID(string UserName , string ClientID)
        {

            try
            {
                using (var data = new SWPEntities())
                {
                    var vehicle = await data.RefreshTokens.FirstOrDefaultAsync(x => x.UserName == UserName && x.ClientID == ClientID);
                    return vehicle != null ? MapToDto(vehicle) : null;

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

        public async Task<RefreshTokenDto> CreateRetoken(RefreshTokenDto refreshTokenDto)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var refreshToken = RefreshTokenMapper.MapToModel(refreshTokenDto);
                    data.RefreshTokens.Add(refreshToken);
                    await data.SaveChangesAsync();
                    return MapToDto(refreshToken);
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

     public async Task<bool> RemoveRefreshToken(RefreshTokenDto refreshTokenDto)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var token = await data.RefreshTokens.FirstOrDefaultAsync(x => x.UserName == refreshTokenDto.UserName && x.ClientID == refreshTokenDto.ClientID);
                    if (token != null)
                    {
                        data.RefreshTokens.Remove(token);
                        await data.SaveChangesAsync();
                        return true;
                    }
                    return false;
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
    
     public async Task<bool> SaveRefreshToken(RefreshTokenDto refreshTokenDto)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var token = await data.RefreshTokens.FirstOrDefaultAsync(x => x.ClientID == refreshTokenDto.ClientID && x.UserName == refreshTokenDto.UserName);
                    if (token != null)
                    {
                        // Update existing Refresh Token
                        token.UserName = refreshTokenDto.UserName;
                        token.ClientID = refreshTokenDto.ClientID;
                        token.IssuedTime = refreshTokenDto.IssuedTime;
                        token.ExpiredTime = refreshTokenDto.ExpiredTime;
                        token.ProtectedTicket = refreshTokenDto.ProtectedTicket;

                        await data.SaveChangesAsync();

                        return true;
                    }
                    else
                    {
                        // Save new Refresh Token
                        var newToken = new RefreshToken
                        {
                            UserId = refreshTokenDto.UserId,
                            UserName = refreshTokenDto.UserName,
                            ClientID = refreshTokenDto.ClientID,
                            IssuedTime = refreshTokenDto.IssuedTime,
                            ExpiredTime = refreshTokenDto.ExpiredTime,
                            ProtectedTicket = refreshTokenDto.ProtectedTicket
                        };

                        data.RefreshTokens.Add(newToken);
                        await data.SaveChangesAsync();

                        return true;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }


    }
}
