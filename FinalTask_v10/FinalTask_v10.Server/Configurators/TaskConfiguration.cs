using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinalTask_v10.Server.Configurators
{
    public class TaskConfiguration : IEntityTypeConfiguration<Schemas.Task>
    {
        public void Configure(EntityTypeBuilder<Schemas.Task> builder)
        {
            builder.ToTable("task");

            builder.HasKey(task => task.Id);

            builder.Property(task => task.Id)
                .UseSerialColumn()
                .HasColumnName("id");

            builder.Property(task => task.Title)
                .IsRequired()
                .HasMaxLength(70)
                .HasColumnName("title");

            builder.Property(task => task.ProjectCode)
                .IsRequired()
                .HasMaxLength(11)
                .HasColumnName("projectcode");

            builder.Property(task => task.IsActive)
                .IsRequired()
                .HasDefaultValue(false)
                .HasColumnName("isactive");

            builder.HasOne(task => task.Project)
                .WithMany(project => project.Tasks)
                .HasForeignKey(task => task.ProjectCode)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(t => t.HasCheckConstraint("CK_Task_Id", "id > 0"));
        }
    }
}
