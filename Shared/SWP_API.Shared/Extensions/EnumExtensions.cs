using SWP_API.Shared.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace SWP_API.Shared.Extensions
{
    public static class EnumExtensions
    {
        //refer to string extensions for the inverse
        public static string Description(this Enum someEnum)
        {
            var memInfo = someEnum.GetType().GetMember(someEnum.ToString());

            if (memInfo != null && memInfo.Length > 0)
            {
                object[] attrs = memInfo[0].GetCustomAttributes(typeof(DescriptionAttribute), false);

                if (attrs != null && attrs.Length > 0)
                    return ((DescriptionAttribute)attrs[0]).Description;
            }
            return someEnum.ToString();
        }

        [Help(@"string FriendlyErrorMessage = someColor.FriendlyErrorMessage();")]
        public static string FriendlyErrorMessage(this Enum someEnum)
        {
            var memInfo = someEnum.GetType().GetMember(someEnum.ToString());

            if (memInfo != null && memInfo.Length > 0)
            {
                object[] attrs = memInfo[0].GetCustomAttributes(typeof(FriendlyErrorMessageAttribute), false);

                if (attrs != null && attrs.Length > 0)
                    return ((FriendlyErrorMessageAttribute)attrs[0]).FriendlyErrorMessage;
            }
            return someEnum.ToString();
        }


    }
}
