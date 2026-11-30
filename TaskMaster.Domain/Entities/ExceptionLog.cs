using System;
using TaskMaster.Domain.Interfaces;

namespace TaskMaster.Domain.Entities
{
    public class ExceptionLog : IEntity
    {
        public int Id { get; set; }
        public int HttpStatusCode { get; set; }
        public string Message { get; set; }
        public DateTime DateTime { get; set; }
        public string TargetSite { get; set; }

        public ExceptionLog(string message, int httpStatusCode,  string targetSite)
        {
            Message = message;
            HttpStatusCode = httpStatusCode;
            DateTime = DateTime.Now;
            TargetSite = targetSite;
        }
        
        public ExceptionLog()
        {
            
        }

    }
}