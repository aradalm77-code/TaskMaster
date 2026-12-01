using TaskMaster.Application.Interfaces;
using TaskMaster.Domain.Entities;

namespace TaskMaster.Application.BaseInfo.ExceptionLogs
{
    public class CreateLog(IExceptionDataAccess exceptionDataAccess, IDb db) : ICreateLog
    {
        public void Create(ICreateLog.Request request)
        {
            ExceptionLog log = new ExceptionLog(request.UserId, request.Description, request.HttpStatusCode, request.TargetSite, request.StackTrace);

            exceptionDataAccess.Save(log);

            db.SaveChanges();
        }
    }
}
