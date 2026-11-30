using System.Linq;
using TaskMaster.Domain.Entities;

namespace TaskMaster.Application.BaseInfo.Users;

public interface ISearchUsers
{
    IQueryable<User> Respond(Request request = null);

    public class Request
    {
        public int? Id { get; set; }
        public string Username { get; set; }
        public string SearchItem { get; set; }
    }
}