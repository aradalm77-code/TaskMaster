using System.Data.Entity.ModelConfiguration;
using TaskMaster.Domain.Entities;
namespace TaskMaster.Persistence.MapEntity
{
    public class ExceptionLogConfiguration : EntityTypeConfiguration<ExceptionLog>
    {
        public ExceptionLogConfiguration()
        {
            ToTable("Logs");
        }
    }
}
