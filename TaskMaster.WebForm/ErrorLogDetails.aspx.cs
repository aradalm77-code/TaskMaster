
using System;
using System.Web.UI;
using TaskMaster.Application.BaseInfo.ExceptionLogs;
using TaskMaster.Domain.Entities;

namespace TaskMaster.WebForm
{
    public partial class ErrorLogDetails : Page
    {

        public IGetLogById GetLogById { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadErrorDetails();
        }

        private void LoadErrorDetails()
        {
            string idValue = Request.QueryString["id"];

            if (!int.TryParse(idValue, out int id) || id <= 0)
            {
                ShowNotFound();
                return;
            }

            ExceptionLog log = GetLogById.Respond(id);

            if (log == null)
            {
                ShowNotFound();
                return;
            }

            DisplayLog(log);
        }

        private void DisplayLog(ExceptionLog log)
        {
            pnlErrorDetails.Visible = true;
            pnlNotFound.Visible = false;

            litId.Text = log.Id.ToString();

            litUserId.Text = log.UserId?.ToString() ?? "System";

            litHttpStatus.Text = log.HttpStatusCode.ToString();

            litHttpStatusCode.Text = log.HttpStatusCode.ToString();

            litDate.Text = log.Date.ToString("yyyy-MM-dd HH:mm:ss");

            litDescription.Text = Server.HtmlEncode(
                log.Description ?? "No description available."
            );

            litTargetSite.Text = Server.HtmlEncode(
                log.TargetSite ?? "Unknown"
            );

            litStackTrace.Text = Server.HtmlEncode(
                log.StackTrace ?? "No stack trace available."
            );
        }

        private void ShowNotFound()
        {
            pnlErrorDetails.Visible = false;
            pnlNotFound.Visible = true;
        }
    }
}
