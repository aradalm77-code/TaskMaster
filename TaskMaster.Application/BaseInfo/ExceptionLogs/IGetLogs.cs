using System.Linq;
using TaskMaster.Domain.Entities;

namespace TaskMaster.Application.BaseInfo.ExceptionLogs
{
    public interface IGetLogs
    {
        IQueryable<ExceptionLog> Respond();
    }
}
