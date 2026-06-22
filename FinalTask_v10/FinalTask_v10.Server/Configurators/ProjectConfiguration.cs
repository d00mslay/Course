using FinalTask_v10.Server.Schemas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace FinalTask_v10.Server.Configurators
{
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.ToTable("project");

            builder.HasKey(project => project.Code);

            builder.Property(project => project.Code)
                .HasMaxLength(11)
                .HasColumnName("code");

            builder.Property(project => project.Title)
                .IsRequired()
                .HasMaxLength(70)
                .HasColumnName("title");

            builder.Property(project => project.IsActive)
                .IsRequired()
                .HasDefaultValue(false)
                .HasColumnName("isactive");
        }
    }
}
