using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskMaster.Domain.Entities;

namespace TaskMaster.Application.BaseInfo.ExceptionLogs
{
    public interface IGetLogs
    {
        IQueryable<ExceptionLog> Respond();
    }
}
