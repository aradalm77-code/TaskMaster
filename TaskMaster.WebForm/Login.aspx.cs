using System;
using System.Web;
using System.Web.UI;
using TaskMaster.Application.BaseInfo.Users;
using TaskMaster.Domain.Exceptions;
using TaskMaster.WebForm.Components;

namespace TaskMaster.WebForm
{
    public partial class Login : Page
    {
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
            try
            {
                var username = LoginUser.Login(new ILoginUser.Request
                {
                    Username = txtUsername.Text,
                    Password = txtPassword.Text
                });
                var cookie = new HttpCookie("Username");

                cookie.Value = username;

                Response.Cookies.Add(cookie);
                Response.Redirect("./Users.aspx");
            }
            catch (AppException ex)
            {
                MessageBox.ShowMessage(
                    ex.Message,
                    MessageControl.MessageType.Error
                );
            }
        }
    }
}