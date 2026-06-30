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
    internal class ResultConfiguration : IEntityTypeConfiguration<Result>
    {
        public void Configure(EntityTypeBuilder<Result> entity)
        {
            entity.HasKey(e => new { e.ParticipantID, e.CompetitionID });

            entity.HasOne(e => e.Participant)
                .WithMany(p => p.Results)
                .HasForeignKey(e => e.ParticipantID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Competition)
                .WithMany(c => c.Results)
                .HasForeignKey(e => e.CompetitionID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.TotalTime)
                .HasDefaultValue(TimeSpan.Zero)
                .IsRequired();

            entity.Property(e => e.TotalPoints)
                .HasDefaultValue(0)
                .IsRequired();

            entity.Property(e => e.PrizePlace)
                .HasDefaultValue(false)
                .IsRequired();
        }
    }
}
