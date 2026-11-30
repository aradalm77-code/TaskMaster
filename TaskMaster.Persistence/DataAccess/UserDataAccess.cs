using System.Linq;
using TaskMaster.Application.BaseInfo.Users;
using TaskMaster.Application.Interfaces;
using TaskMaster.Domain.Entities;

namespace TaskMaster.Persistence.DataAccess;

public class UserDataAccess(ISearchUsers searchUser, IDb db) : IUserDataAccess
{
    public void Add(User user)
    {
        db.Add(user);
    }

    public void Edit(User user)
    {
        db.Update(user);
    }

    public void RemoveById(int id)
    {
        var user = searchUser.Respond(new ISearchUsers.Request { Id = id }).SingleOrDefault();

        Remove(user);
    }

    public User GetByUsername(string username)
    {
        return searchUser.Respond(new ISearchUsers.Request { Username = username }).SingleOrDefault();
    }

    private void Remove(User user)
    {
        db.Remove(user);
    }
}