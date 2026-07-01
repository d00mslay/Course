using FinalTask_v10.Server.Schemas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinalTask_v10.Server.Configurators
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("employee");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id");

            builder.Property(e => e.FIO)
                .HasMaxLength(40)
                .HasColumnName("fio");

            builder.Property(e => e.Password)
                .HasMaxLength(64)
                .HasColumnName("password");

            builder.ToTable(t => t.HasCheckConstraint("CK_Employee_Id", "id > 0"));
        }
    }
}
