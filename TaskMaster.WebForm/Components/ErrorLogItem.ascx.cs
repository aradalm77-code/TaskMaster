using System;

namespace TaskMaster.WebForm.Components
{
    public partial class ErrorLogItem : System.Web.UI.UserControl
    {
        public void SetLog(
            int id,
            int? userId,
            int httpStatusCode,
            string description,
            string targetSite,
            DateTime date)
        {
            logRow.Attributes["logId"] = id.ToString();

            litExceptionType.Text = $"HTTP {httpStatusCode}";
            litMessage.Text = description;
            litSource.Text = targetSite;

            litUserId.Text = userId?.ToString() ?? "System";

            litCreatedAt.Text = date.ToString("MMM dd, yyyy HH:mm");

            lnkDetails.HRef =
                ResolveUrl("~/ErrorLogDetails.aspx?id=" + id);
        }
    }
}