using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.Shared.Handlers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.BL
{
    public class SECURITY_ROLELogic : LogicBase<SECURITY_ROLEDto, SECURITY_ROLE>    
    {
        public async Task<List<SECURITY_ROLEDto>> GetSecurityRoles()
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var models = await data.SECURITY_ROLE.ToListAsync();
                    if (models.Any())
                    {
                        return models.Select(model => SECURITY_ROLEDtoMapper.MapToDto(model)).ToList();
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return null;
            }
        }


        public async Task<String> GetSecurityCode(string description)
        {
            try
            {
                using (var data = new SWPEntities())
                {
                    var models = await data.SECURITY_ROLE.FirstOrDefaultAsync(x => x.DESCRIPTION == description);
                    if (models != null)
                    {
                        return models.CODE;
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return null;
            }
        }   
    }
}
