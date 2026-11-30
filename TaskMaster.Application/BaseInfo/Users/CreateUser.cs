using System;
using System.Text.RegularExpressions;
using TaskMaster.Application.Extensions;
using TaskMaster.Application.Interfaces;
using TaskMaster.Domain.Entities;
using TaskMaster.Domain.Exceptions;
using static TaskMaster.Domain.Enums.PersonGender;
using static TaskMaster.Domain.Enums.UserRole;


namespace TaskMaster.Application.BaseInfo.Users;

public class CreateUser(IUserDataAccess userDataAccess, IDb db, IHashPassword hashPassword) : ICreateUser
{
    public User UserRegister(ICreateUser.Req req)
    {
        // ---------- input validations ----------

        if (req.Password != req.ConfirmPassword)
            throw new AppException("Please confirm your password correctly");

        if (!int.TryParse(req.Age, out var age))
            throw new AppException("Age must be a valid number.");

        if (string.IsNullOrWhiteSpace(req.UserName))
            throw new AppException("Please enter your Username name");

        if (string.IsNullOrWhiteSpace(req.FirstName))
            throw new AppException("Please enter your Firstname");

        if (string.IsNullOrWhiteSpace(req.LastName))
            throw new AppException("Please enter your Lastname");

        if (
            req.Password.Length < 8 ||
            !Regex.IsMatch(req.Password, @"[A-Z]") ||
            !Regex.IsMatch(req.Password, @"[a-z]") ||
            !Regex.IsMatch(req.Password, @"[^a-zA-Z0-9]"))
            throw new AppException("Password must contain at least 8 characters," +
                                   " one uppercase letter, one lowercase letter, and one special character.");


        if (Convert.ToInt32(req.Age) > 80 || Convert.ToInt32(req.Age) < 9)
            throw new AppException("Your age must be between 9 and 80");

        if (string.IsNullOrWhiteSpace(req.Gender)) throw new AppException("Please select your gender.");

        if (string.IsNullOrWhiteSpace(req.Role)) throw new AppException("Please select your role.");

        var phoneNumberPatern = @"^\+?[0-9]{7,15}$";

        var phoneNumber = req.PhoneNumber.ForamtPhoneNumber();

        if (!Regex.IsMatch(phoneNumber, phoneNumberPatern))
            throw new AppException("the phone number format is invalid.");


        var (role, gender) = CastEnums(req.Role, req.Gender);

        if (UserExists(req.UserName))
            throw new AppException("User with this Username already exists");

        var password = hashPassword.Hash(req.Password);

        var person = new Person(req.FirstName, req.LastName, age, gender);
        var user = new User(person, req.UserName, phoneNumber, password, role);

        userDataAccess.Add(user);
        db.SaveChanges();

        return user;
    }

    private bool UserExists(string username)
    {
        var response = userDataAccess.GetByUsername(username);
        if (response != null) return true;
        return false;
    }

    private (Role, Gender) CastEnums(string role, string gender)
    {
        var castedGender = Gender.Male;
        var castedRole = Role.Designer;

        switch (gender)
        {
            case "male":
                castedGender = Gender.Male;
                break;
            case "female":
                castedGender = Gender.Female;
                break;
        }

        switch (role)
        {
            case "Designer":
                castedRole = Role.Designer;
                break;
            case "Intern":
                castedRole = Role.Intern;
                break;
        }

        return (castedRole, castedGender);
    }
}