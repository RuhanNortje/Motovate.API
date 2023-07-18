using System;

namespace SWP_API.ErrorHandler.Services.Logging
{
    public class LogUtility
    {

        /// <summary>
        /// This methods formats an error message so that it is 
        /// in a nice format for the event log or other places
        /// </summary>
        /// <param name="x">The exception</param>
        /// <returns>A formatted error message</returns>
        public static string BuildExceptionMessage(Exception x)
        {

            Exception logException = x;
            logException = FindLastInnerException(logException);

            string strErrorMsg = "";

            try
            {
                strErrorMsg += Environment.NewLine + "Error in Path :" + System.Web.HttpContext.Current.Request.Path;
            }
            catch (Exception)
            {
                
            }

            try
            {
                // Get the QueryString along with the Virtual Path
                strErrorMsg += Environment.NewLine + "Raw Url :" + System.Web.HttpContext.Current.Request.RawUrl;
            }
            catch (Exception)
            {

            }


            // Get the error message
            strErrorMsg += Environment.NewLine + "Message :" + logException.Message;

            // Source of the message
            strErrorMsg += Environment.NewLine + "Source :" + logException.Source;

            // Stack Trace of the error

            strErrorMsg += Environment.NewLine + "Stack Trace :" + logException.StackTrace;

            // Method where the error occurred
            strErrorMsg += Environment.NewLine + "TargetSite :" + logException.TargetSite;
            return strErrorMsg;
        }

        private static Exception FindLastInnerException(Exception ex)
        {
            Exception result = ex;
            if (result.InnerException != null)
            {
                result = FindLastInnerException(result.InnerException);
            }

            return result;
        }
    }
}