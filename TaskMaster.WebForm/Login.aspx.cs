using System;
using System.Web;
using TaskMaster.Application.BaseInfo.Users;
using TaskMaster.WebForm.Components;
using TaskMaster.WebForm.Delegate;

namespace TaskMaster.WebForm
{
    public partial class Login : BasePage
    {
        protected override MessageControl MessageControl => MessageBox;
        public IHashPassword HashPassword { get; set; }
        public ILoginUser LoginUser { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            var username = Request.Cookies["Username"];

            if (username != null) Response.Redirect("./Users.aspx");
        }

        public void Signin(object sender, EventArgs e)
        {
            ExecuteSafely(() =>
            {
                var username = LoginUser.Login(new ILoginUser.Request
                {
                    Username = txtUsername.Text,
                    Password = txtPassword.Text
                });
                var cookie = new HttpCookie("UserId");

                cookie.Value = username;

                Response.Cookies.Add(cookie);
                Response.Redirect("./Users.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            });
        }
    }
}