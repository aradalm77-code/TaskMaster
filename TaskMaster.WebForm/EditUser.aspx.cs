using System;
using System.Linq;
using System.Web.UI;
using TaskMaster.Application.BaseInfo.Users;
using TaskMaster.Domain.Entities;
using TaskMaster.Domain.Enums;
using TaskMaster.Domain.Exceptions;
using TaskMaster.WebForm.Components;

namespace TaskMaster.WebForm
{
    public partial class EditUser : Page
    {
        private string UserId => Request.QueryString["id"];
        public IUpdateUser editUser { get; set; }

        public ISearchUsers searchUsers { get; set; }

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
                var item = searchUsers.Respond(new ISearchUsers.Request { Id = Convert.ToInt32(UserId) }).Select(i => new
                {
                    i.Person.FirstName,
                    i.Person.LastName,
                    i.Username,
                    i.Person.Age,
                    i.Person.Gender,
                    i.Role
                }
                ).SingleOrDefault();

                if (item != null)
                {
                    txtFirstName.Text = item.FirstName;
                    txtLastName.Text = item.LastName;
                    txtUsername.Text = item.Username;
                    tboxAge.Text = item.Age.ToString();
                    _Gender = item.Gender == PersonGender.Gender.Male ? "male" : "female";
                    _Role = item.Role == UserRole.Role.Intern ? "Intern" : "Designer";
                    UpdateGenderSelection();
                    UpdateRoleSelection();
                }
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

        public void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var firstName = txtFirstName.Text.Trim();
                var lastName = txtLastName.Text.Trim();
                var username = txtUsername.Text.Trim();
                var password = txtPassword.Text.Trim();
                var gender = _Gender;
                var role = _Role;
                var ageText = tboxAge.Text.Trim();


                var person = new Person
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Gender = gender == "male" ? PersonGender.Gender.Male : PersonGender.Gender.Female,
                    Age = int.TryParse(ageText, out var age) ? age : 0
                };
                var user = new User
                {
                    Id = Convert.ToInt32(UserId),
                    Username = username,
                    Password = password,
                    Role = role == "Intern" ? UserRole.Role.Intern : UserRole.Role.Designer,
                    Person = person
                };

                editUser.EditUser(new IUpdateUser.Request { User = user, Person = person });
            }
            catch (AppException ex)
            {
                MessageBox.ShowMessage(
                    ex.Message,
                    MessageControl.MessageType.Error
                    );
            }

            Response.Redirect("Users.aspx");
        }
    }
}