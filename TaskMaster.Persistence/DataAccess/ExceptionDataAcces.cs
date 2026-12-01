using TaskMaster.Application.BaseInfo.ExceptionLogs;
using TaskMaster.Application.Interfaces;
using TaskMaster.Domain.Entities;

namespace TaskMaster.Persistence.DataAccess;

public class ExceptionDataAccess(IDb db) : IExceptionDataAccess
{
    public void Save(ExceptionLog log)
    {
        db.Add(log);
    }
}