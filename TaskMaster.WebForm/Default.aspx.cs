using System;
using System.Web;
using System.Web.UI;
using TaskMaster.Application.BaseInfo.Users;
using TaskMaster.Domain.Entities;
using TaskMaster.Domain.Exceptions;
using TaskMaster.WebForm.Components;
namespace TaskMaster.WebForm
{
    public partial class Default : Page
    {
        public ICreateUser CreateUser { get; set; }

        // Selected Gender
        private string _gender
        {
            get => hfGender.Value;
            set => hfGender.Value = value;
        }

        // Selected Role
        private string _role
        {
            get => hfRole.Value;
            set => hfRole.Value = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                throw new Exception();
                _gender = string.Empty;
                _role = "Intern";

                UpdateGenderSelection();
                UpdateRoleSelection();
            }
        }

        // -------------------------
        // Gender Selection
        // -------------------------
        protected void SelectMaleGender(object sender, EventArgs e)
        {
            _gender = "male";

            UpdateGenderSelection();
        }

        protected void SelectFemaleGender(object sender, EventArgs e)
        {
            _gender = "female";

            UpdateGenderSelection();
        }

        private void UpdateGenderSelection()
        {
            genderoptionMale.CssClass = "gender-option";
            genderoptionFemale.CssClass = "gender-option";

            if (_gender == "male")
                genderoptionMale.CssClass += " active";
            else if (_gender == "female") genderoptionFemale.CssClass += " active";
        }

        // -------------------------
        // Role Selection
        // -------------------------

        protected void SelectRoleIntern(object sender, EventArgs e)
        {
            _role = "Intern";

            UpdateRoleSelection();
        }

        protected void SelectRoleDesigner(object sender, EventArgs e)
        {
            _role = "Designer";

            UpdateRoleSelection();
        }

        private void UpdateRoleSelection()
        {
            RoleSelectIntern.CssClass = "role-option";
            RoleSelectDesigner.CssClass = "role-option";

            if (_role == "Intern")
                RoleSelectIntern.CssClass += " active";
            else if (_role == "Designer") RoleSelectDesigner.CssClass += " active";

            lblRoleBadge.Text = _role.ToUpperInvariant();
        }

        // -------------------------
        // User Registration
        // -------------------------
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                var req = new ICreateUser.Req
                {
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    UserName = txtUsername.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Password = txtPassword.Text,
                    ConfirmPassword = txtConfirmPassword.Text,
                    Age = tboxAge.Text,
                    Gender = _gender,
                    Role = _role
                };

                User user = CreateUser.UserRegister(req);

                var cookie = new HttpCookie("UserId");

                cookie.Value = user.Id.ToString();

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