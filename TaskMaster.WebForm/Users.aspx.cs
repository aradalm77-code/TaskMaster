using System;
using System.Linq;
using System.Web.UI.WebControls;
using TaskMaster.Application.BaseInfo.Users;
using TaskMaster.Domain.Entities;
using TaskMaster.WebForm.Components;
using TaskMaster.WebForm.Delegate;

namespace TaskMaster.WebForm
{
    public partial class Users : BasePage
    {
        protected override MessageControl MessageControl => MessageBox;
        private const int PageSize = 6;
        public ISearchUsers SearchUser { get; set; }

        public int CurrentPageNumber
        {
            get =>
                ViewState["CurrentPageNumber"] != null
                    ? (int)ViewState["CurrentPageNumber"]
                    : 0;
            set => ViewState["CurrentPageNumber"] = value;
        }

        private int Totalpages
        {
            get =>
                ViewState["Totalpages"] != null
                    ? (int)ViewState["Totalpages"]
                    : 0;
            set => ViewState["Totalpages"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            var username = Request.Cookies["UserId"];
            throw new ArgumentException("test");

            if (username is null) Response.Redirect("./Login.aspx");
            CurrentPageNumber = 0;
            LoadUsers();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }


        private void LoadUsers()
        {
            ExecuteSafely(() =>
            {
                var request = new ISearchUsers.Request
                {
                    SearchItem = txtSearch.Text.Trim()
                };

                var result = SearchUser.Respond(request);

                var totalItems = result.Count();
                var totalPages = (int)Math.Ceiling((double)totalItems / PageSize);

                result = result.OrderBy(u => u.Id)
                    .Skip(CurrentPageNumber * PageSize)
                    .Take(PageSize);

                Totalpages = totalPages;

                if (Totalpages <= 0)
                {
                    CurrentPageNumber = 0;
                }
                else
                {
                    if (CurrentPageNumber >= Totalpages) CurrentPageNumber = Totalpages - 1;
                }

                var items = result
                    .Select(user => new
                    {
                        User = user,
                        user.Person
                    })
                    .ToList();

                UsersRepeater.ItemDataBound -= UsersRepeater_ItemDataBound;
                UsersRepeater.ItemDataBound += UsersRepeater_ItemDataBound;

                UsersRepeater.DataSource = items;
                UsersRepeater.DataBind();

                // Update pagination information
                CurrentPage.InnerText = Totalpages > 0
                    ? $"Page {CurrentPageNumber + 1} of {Totalpages}"
                    : "Page 0 of 0";

                // Enable / Disable buttons
                btnPreviousPage.Enabled = CurrentPageNumber > 0;

                btnNextPage.Enabled =
                    Totalpages > 0 &&
                    CurrentPageNumber < Totalpages - 1;
            });
        }

        private void UsersRepeater_ItemDataBound(
            object sender,
            RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item &&
                e.Item.ItemType != ListItemType.AlternatingItem)
                return;

            dynamic data = e.Item.DataItem;

            User user = data.User;
            Person person = data.Person;

            var component = e.Item.FindControl("UserItem")
                as UserItem;

            if (component == null || user == null || person == null) return;

            component.SetUser(user, person);
        }

        // Next page
        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            if (CurrentPageNumber >= Totalpages - 1) return;

            CurrentPageNumber++;

            LoadUsers();
        }

        // Previous page
        protected void btnPreviousPage_Click(object sender, EventArgs e)
        {
            if (CurrentPageNumber <= 0) return;

            CurrentPageNumber--;

            LoadUsers();
        }
    }
}