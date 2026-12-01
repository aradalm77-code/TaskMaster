using System.Linq;
using TaskMaster.Domain.Entities;

namespace TaskMaster.Application.BaseInfo.ExceptionLogs
{
    public class GetLogs(IExceptionDataAccess exceptionDataAccess) : IGetLogs
    {
        public IQueryable<ExceptionLog> Respond()
        {
            return exceptionDataAccess.GetLogs();
        }
    }
}
