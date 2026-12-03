using System;
using System.Linq;
using System.Web.UI.WebControls;
using TaskMaster.Application.BaseInfo.ExceptionLogs;
using TaskMaster.Domain.Entities;
using TaskMaster.WebForm.Components;
using TaskMaster.WebForm.Delegate;

namespace TaskMaster.WebForm
{
    public partial class ErrorLogs : BasePage
    {
        protected override MessageControl MessageControl => MessageBox;
        public IGetLogs GetLogs { get; set; }
        private const int PageSize = 10;

        private int CurrentPageNumber
        {
            get => ViewState["CurrentPageNumber"] == null
                ? 0
                : (int)ViewState["CurrentPageNumber"];

            set => ViewState["CurrentPageNumber"] = value;
        }

        private int TotalPages
        {
            get => ViewState["TotalPages"] == null
                ? 0
                : (int)ViewState["TotalPages"];

            set => ViewState["TotalPages"] = value;
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadErrorLogs();
        }

        private void LoadErrorLogs()
        {
            ExecuteSafely(() =>
            {
                var logs = GetLogs.Respond();

                if (logs == null)
                    throw new InvalidOperationException("Logs query is null.");

                int totalRecords = logs.Count();

                TotalPages = (int)Math.Ceiling(
                    totalRecords / (double)PageSize
                );

                if (TotalPages > 0 && CurrentPageNumber >= TotalPages)
                    CurrentPageNumber = TotalPages - 1;

                var currentLogs = logs
                    .OrderByDescending(x => x.Date)
                    .Skip(CurrentPageNumber * PageSize)
                    .Take(PageSize)
                    .ToList();

                ErrorLogsRepeater.DataSource = currentLogs;
                ErrorLogsRepeater.DataBind();

                litTotalErrors.Text = totalRecords.ToString();

                litStartRecord.Text = totalRecords == 0
                    ? "0"
                    : (CurrentPageNumber * PageSize + 1).ToString();

                litEndRecord.Text = Math.Min(
                    (CurrentPageNumber + 1) * PageSize,
                    totalRecords
                ).ToString();

                litCurrentPage.Text = (CurrentPageNumber + 1).ToString();
                litTotalPages.Text = Math.Max(TotalPages, 1).ToString();

                pnlEmptyState.Visible = totalRecords == 0;

                btnPreviousPage.Enabled = CurrentPageNumber > 0;
                btnNextPage.Enabled = CurrentPageNumber < TotalPages - 1;
            });
        }

        protected void ErrorLogsRepeater_ItemDataBound(
            object sender,
            RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            var log = e.Item.DataItem as ExceptionLog;

            if (log == null)
                return;

            var component = e.Item.FindControl("ErrorLogItem")
                as Components.ErrorLogItem;

            if (component == null)
                return;

            component.SetLog(
                log.Id,
                log.UserId,
                log.HttpStatusCode,
                log.Description,
                log.TargetSite,
                log.Date
            );
        }

        protected void btnPreviousPage_Click(object sender, EventArgs e)
        {
            if (CurrentPageNumber <= 0)
                return;

            CurrentPageNumber--;
            LoadErrorLogs();
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            if (CurrentPageNumber >= TotalPages - 1)
                return;

            CurrentPageNumber++;
            LoadErrorLogs();
        }
    }
}