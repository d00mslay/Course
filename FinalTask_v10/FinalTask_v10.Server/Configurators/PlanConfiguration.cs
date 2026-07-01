using FinalTask_v10.Server.Schemas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinalTask_v10.Server.Configurators
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.ToTable("plan");

            builder.HasKey(plan => plan.Id);

            builder.Property(plan => plan.Id)
                .UseSerialColumn()
                .HasColumnName("id");

            builder.Property(plan => plan.TaskId)
                .IsRequired()
                .HasColumnName("taskid");

            builder.Property(plan => plan.EmployeeId)
                .IsRequired()
                .HasColumnName("employeeid");

            builder.Property(plan => plan.CompletionDate)
                .IsRequired()
                .HasColumnName("completiondate");

            builder.Property(plan => plan.TimeAmount)
                .IsRequired()
                .HasColumnName("timeamount");

            builder.Property(plan => plan.Description)
                .HasMaxLength(100)
                .HasDefaultValue("Нет описания")
                .HasColumnName("description");

            builder.HasOne(plan => plan.Task)
                .WithMany(task => task.Plans)
                .HasForeignKey(plan => plan.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(plan => plan.Employee)
                .WithMany(emp => emp.Plans)
                .HasForeignKey(plan => plan.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(t => t.HasCheckConstraint("CK_Plan_Timeamount", "timeamount > 0 and timeamount <= 24"));

        }
    }
}
