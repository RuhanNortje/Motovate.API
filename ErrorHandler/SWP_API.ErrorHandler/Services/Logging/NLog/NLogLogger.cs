using System;
using NLog;

namespace SWP_API.ErrorHandler.Services.Logging.NLog
{
    public class NLogLogger : ILogger
    {
        private Logger Logger { get; }

        public NLogLogger()
        {
            try
            {
                Logger = LogManager.GetCurrentClassLogger();
            }
            catch (Exception)
            {
            }
        }

        public void Info(string message)
        {
            try
            {
                Logger.Info(message);
            }
            catch (Exception)
            {
            }
        }

        public void Warn(string message)
        {
            try
            {
                Logger.Warn(message);
            }
            catch (Exception)
            {
            }
        }

        public void Debug(string message)
        {
            try
            {
                Logger.Debug(message);
            }
            catch (Exception)
            {
            }
        }

        public void Error(string message)
        {
            try
            {
                Logger.Error(message);
            }
            catch (Exception)
            {
            }            
        }

        public void Error(Exception x)
        {
            try
            {
                Error(LogUtility.BuildExceptionMessage(x));
            }
            catch (Exception)
            {
            }
        }

        public void Error(string message, Exception x)
        {
            try
            {
                Logger.Error(x, message);
            }
            catch (Exception)
            {
            }
        }

        public void Fatal(string message)
        {
            try
            {
                Logger.Fatal(message);
            }
            catch (Exception)
            {
            }
        }

        public void Fatal(Exception x)
        {
            try
            {
                Fatal(LogUtility.BuildExceptionMessage(x));
            }
            catch (Exception)
            {
            }
        }
    }
}