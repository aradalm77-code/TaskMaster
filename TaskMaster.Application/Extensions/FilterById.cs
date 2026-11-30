using System.Linq;
using TaskMaster.Domain.Interfaces;

namespace TaskMaster.Application.Extensions;

public static class FilterByIds
{
    public static IQueryable<TEntity> FilterById<TEntity>(this IQueryable<TEntity> items, int id)
        where TEntity : class, IEntity
    {
        return items.Where(i => i.Id == id);
    }
}