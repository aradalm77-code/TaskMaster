using TaskMaster.Domain.Entities;

namespace TaskMaster.Application.BaseInfo.Users;

public interface IUserDataAccess
{
    void Add(User user);
    void RemoveById(int id);
    void Edit(User user);
    User GetByUsername(string username);
}