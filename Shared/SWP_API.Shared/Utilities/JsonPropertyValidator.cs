
using Newtonsoft.Json;
using SWP_API.Shared.Extensions;
using System;
using System.CodeDom;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web.UI;

namespace SWP_API.Shared.Utilities
{
    public static class JsonPropertyValidator<TDto> where TDto : class, new()
        
    {
        public static bool ValidateObj(TDto objToValidate, out string ErrorMsg)
        {
            string errorMsg = "";
            if (objToValidate == null)
            {
                ErrorMsg = "Cannot validate empty object";
                return false;
            }
            var parent = objToValidate;
            try
            {

                var parentProperties = parent.GetType().GetProperties();
                foreach(var prop in parentProperties)
                { 
                    if(prop.GetCustomAttributes(typeof(JsonRequiredAttribute), false).Any())
                    {
                        var propertyValue = prop.GetValue(parent);
                        if (propertyValue == null)
                        {
                            errorMsg += $@"Property {prop.Name} is required{Environment.NewLine}";
                            continue;
                        }

                        if(prop.PropertyType == typeof(string))
                        {
                            if(propertyValue.ToString().IsNullOrWhitespace())
                            {
                                errorMsg += $@"Property {prop.Name} does not contain a valid value{Environment.NewLine}"; 
                            }
                            continue;
                        }
                        if (prop.PropertyType == typeof(int))
                        {
                            if (!int.TryParse(propertyValue.ToString(), out var res))
                            {
                                errorMsg += $@"Property {prop.Name} does not contain a valid value{Environment.NewLine}";
                            }
                            continue;
                        }
                        if (prop.PropertyType.IsClass)
                        {
                            if(!JsonPropertyValidator<object>.ValidateObj(propertyValue, out var childErrorMsg))
                            {
                                errorMsg += childErrorMsg;
                            }
                        }
                    }
                }

                ErrorMsg = errorMsg;

                return ErrorMsg == "" ? true : false;
            }
            catch (System.Exception ex)
            {
                Handlers.ErrorHandler.LogException(ex);
                ErrorMsg = ex.Message;
                return false;
            }
        }

    }
}
