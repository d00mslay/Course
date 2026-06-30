using SQL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SQL.Configurations
{
    internal class ParticipantConfiguration : IEntityTypeConfiguration<Participant>
    {
        public void Configure(EntityTypeBuilder<Participant> entity)
        {
            entity.HasKey(e => e.ParticipantID);

            entity.Property(e => e.ParticipantID)
                .UseIdentityColumn(1, 1);

            entity.Property(e => e.FIO)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(30);

            entity.HasIndex(e => e.Email)
                .IsUnique();

            entity.Property(e => e.DateOfBirth)
                .IsRequired();

            entity.ToTable(t => t.HasCheckConstraint("CK_Participants_DateOfBirth",
                "DateOfBirth > '1940-01-01' AND DateOfBirth < '2100-12-31'"));

            entity.Property(e => e.EmailLower)
                .HasComputedColumnSql("LOWER([Email])", stored: true);

            entity.HasIndex(e => e.EmailLower)
                .HasDatabaseName("IX_Participants_EmailLower");
        }
    }
}
