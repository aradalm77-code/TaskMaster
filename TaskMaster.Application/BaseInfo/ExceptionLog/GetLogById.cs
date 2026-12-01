using System.Linq;
using TaskMaster.Domain.Entities;

namespace TaskMaster.Application.BaseInfo.ExceptionLogs
{
    public class GetLogById(IExceptionDataAccess exceptionDataAccess) : IGetLogById
    {
        public ExceptionLog Respond(int id)
        {
            return exceptionDataAccess.GetLogs().FirstOrDefault(x => x.Id == id);
        }
    }
}
