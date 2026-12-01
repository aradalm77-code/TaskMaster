namespace TaskMaster.Application.BaseInfo.ExceptionLogs
{
    public interface ICreateLog
    {
        void Create(Request request);
        class Request
        {
            public int? UserId { get; set; }
            public string Description { get; set; }
            public string TargetSite { get; set; }
            public string StackTrace { get; set; }
            public int HttpStatusCode { get; set; }
        }
    }
}
