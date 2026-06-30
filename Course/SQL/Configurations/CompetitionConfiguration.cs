using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SQL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQL.Configurations
{
    internal class CompetitionConfiguration : IEntityTypeConfiguration<Competition>
    {
        public void Configure(EntityTypeBuilder<Competition> entity)
        {
            entity.HasKey(e => e.CompetitionID);

            entity.Property(e => e.CompetitionID)
                .HasDefaultValueSql("NEWID()");

            entity.HasOne(e => e.Group)
                .WithMany(g => g.Competitions)
                .HasForeignKey(e => e.GroupID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Track)
                .WithMany(t => t.Competitions)
                .HasForeignKey(e => e.TrackID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.CompetitionDate)
                .IsRequired();

            entity.ToTable(t => t.HasCheckConstraint("CK_Competitions_CompetitionDate",
                "CompetitionDate > '1980-01-01' AND CompetitionDate < '2100-12-31'"));
        }
    }
}
