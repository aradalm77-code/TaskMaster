using TaskMaster.Domain.Entities;

namespace TaskMaster.Application.BaseInfo.ExceptionLogs
{
    public interface IExceptionDataAccess
    {
        void Save(ExceptionLog log);
    }
}