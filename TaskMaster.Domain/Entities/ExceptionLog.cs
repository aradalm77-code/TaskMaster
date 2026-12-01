using System;
using TaskMaster.Domain.Interfaces;

namespace TaskMaster.Domain.Entities
{
    public class ExceptionLog : IEntity
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public int HttpStatusCode { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public string TargetSite { get; set; }
        public string StackTrace { get; set; }

        public ExceptionLog(int? userId, string message, int httpStatusCode, string targetSite, string stackTrace)
        {
            UserId = userId;
            Description = message;
            HttpStatusCode = httpStatusCode;
            Date = DateTime.Now;
            TargetSite = targetSite;
            StackTrace = stackTrace;
        }

        public ExceptionLog()
        {

        }

    }
}