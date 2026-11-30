using System;
using System.Web.UI;
using TaskMaster.Application.BaseInfo.Users;
using TaskMaster.Domain.Exceptions;
using TaskMaster.WebForm.Components;
using TaskMaster.Application.BaseInfo.ExceptionLog;
namespace TaskMaster.WebForm
{
    public partial class Default : Page
    {
        public IExceptionDataAccess exceptionDataAccess { get; set; }
        public ICreateUser CreateUser { get; set; }

        // Selected Gender
        private string _Gender
        {
            get => hfGender.Value;
            set => hfGender.Value = value;
        }

        // Selected Role
        private string _Role
        {
            get => hfRole.Value;
            set => hfRole.Value = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                _Gender = string.Empty;
                _Role = "Intern";

                UpdateGenderSelection();
                UpdateRoleSelection();
            }
        }

        // -------------------------
        // Gender Selection
        // -------------------------
        protected void SelectMaleGender(object sender, EventArgs e)
        {
            _Gender = "male";

            UpdateGenderSelection();
        }

        protected void SelectFemaleGender(object sender, EventArgs e)
        {
            _Gender = "female";

            UpdateGenderSelection();
        }

        private void UpdateGenderSelection()
        {
            genderoptionMale.CssClass = "gender-option";
            genderoptionFemale.CssClass = "gender-option";

            if (_Gender == "male")
                genderoptionMale.CssClass += " active";
            else if (_Gender == "female") genderoptionFemale.CssClass += " active";
        }

        // -------------------------
        // Role Selection
        // -------------------------

        protected void SelectRoleIntern(object sender, EventArgs e)
        {
            _Role = "Intern";

            UpdateRoleSelection();
        }

        protected void SelectRoleDesigner(object sender, EventArgs e)
        {
            _Role = "Designer";

            UpdateRoleSelection();
        }

        private void UpdateRoleSelection()
        {
            RoleSelectIntern.CssClass = "role-option";
            RoleSelectDesigner.CssClass = "role-option";

            if (_Role == "Intern")
                RoleSelectIntern.CssClass += " active";
            else if (_Role == "Designer") RoleSelectDesigner.CssClass += " active";

            lblRoleBadge.Text = _Role.ToUpperInvariant();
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
                    Gender = _Gender,
                    Role = _Role
                };

                CreateUser.UserRegister(req);

                Response.Redirect("./Users.aspx");
            }
            catch (AppException ex)
            {
                MessageBox.ShowMessage(
                    ex.Message,
                    MessageControl.MessageType.Error
                );
            }
            catch (Exception ex)
            {
                exceptionDataAccess.Save(new IExceptionDataAccess.Request
                {
                    Message = ex.Message,
                    HttpStatusCode = ex.HResult,
                    TargetSite = ex.TargetSite.Name
                });
            }
        }
    }
}