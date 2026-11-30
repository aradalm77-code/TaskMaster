using System;
using TaskMaster.Application.BaseInfo.ExceptionLog;
using TaskMaster.Application.Interfaces;
using TaskMaster.Domain.Entities;
using TaskMaster.Domain.Exceptions;

namespace TaskMaster.Persistence.DataAccess;

public class ExceptionDataAccess(IDb db) : IExceptionDataAccess
{
    public void Save(IExceptionDataAccess.Request request)
    {
        ExceptionLog log = new ExceptionLog(request.Message, request.HttpStatusCode, request.TargetSite);
        
        db.Add(log);
    }
}