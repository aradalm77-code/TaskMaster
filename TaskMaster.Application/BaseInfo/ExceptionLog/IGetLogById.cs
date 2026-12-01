using TaskMaster.Domain.Entities;

namespace TaskMaster.Application.BaseInfo.ExceptionLogs
{
    public interface IGetLogById
    {
        ExceptionLog Respond(int id);
    }
}
