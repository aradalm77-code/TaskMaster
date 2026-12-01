using System.Data.Entity.ModelConfiguration;
using TaskMaster.Domain.Entities;

namespace TaskMaster.Persistence.MapEntity
{
    internal class PersonConfiguration : EntityTypeConfiguration<Person>
    {
        public PersonConfiguration()
        {
            ToTable("Persons");
        }
    }
}
