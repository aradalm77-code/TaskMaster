using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskMaster.Application.BaseInfo.ExceptionLogs;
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
