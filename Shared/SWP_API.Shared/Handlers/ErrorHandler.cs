using System;
using SWP_API.ErrorHandler.Services.Logging;

namespace SWP_API.Shared.Handlers
{
    public static class ErrorHandler
    {
        public static void LogException(Exception e)
        {
            LogFactory.Logger().Error(e);
        }

        public static void LogMessage(string message)
        {
            LogFactory.Logger().Info(message);
        }
    }
}
