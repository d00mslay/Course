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
    internal class TrackConfiguration : IEntityTypeConfiguration<Track>
    {
        public void Configure(EntityTypeBuilder<Track> entity)
        {
            entity.HasKey(e => e.TrackID);

            entity.Property(e => e.TrackID)
                .UseIdentityColumn(1, 1);

            entity.HasOne(e => e.Race)
                .WithMany(r => r.Tracks)
                .HasForeignKey(e => e.RaceID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Trail)
                .WithMany(t => t.Tracks)
                .HasForeignKey(e => e.TrailID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
