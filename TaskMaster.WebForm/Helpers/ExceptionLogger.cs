using Autofac;
using Autofac.Integration.Web;
using System;
using System.Diagnostics;
using System.Linq;
using System.Web;
using TaskMaster.Application.BaseInfo.ExceptionLogs;

namespace TaskMaster.WebForm.Helpers
{
    public static class ExceptionLogger
    {
        public static void LogException(Exception ex)
        {
            try
            {
                var context = HttpContext.Current;

                var containerProvider = ((IContainerProviderAccessor)context.ApplicationInstance).ContainerProvider;

                var createLog = containerProvider.RequestLifetime.Resolve<ICreateLog>();

                var userId = context.Request?.Cookies["UserId"] != null ? int.Parse(context.Request.Cookies["UserId"].Value) : 0;

                var stackTrace = new StackTrace(ex, true);

                var frame = stackTrace.GetFrames()?.FirstOrDefault(f => f.GetMethod() != null);

                createLog.Create(new ICreateLog.Request
                {
                    UserId = userId,
                    Description = ex.Message,
                    HttpStatusCode = ex is HttpException httpException ? httpException.GetHttpCode() : 0,
                    TargetSite = frame?.GetMethod()?.ToString() ?? "Unknown",
                    StackTrace = ex.StackTrace,
                });
            }
            catch (Exception exception)
            {
                Trace.TraceError($"Failed to save application error log: {exception}");
            }
        }
    }
}