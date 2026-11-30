using System;
using TaskMaster.Domain.Entities;

namespace TaskMaster.Application.BaseInfo.ExceptionLog
{
    public interface IExceptionDataAccess
    {
        void Save(Request request);

        class Request
        {
            public string Message { get; set; }
            public string TargetSite { get; set; }
            public int HttpStatusCode { get; set; }
        }
    }
}