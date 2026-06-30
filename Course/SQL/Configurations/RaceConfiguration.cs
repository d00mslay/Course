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
    internal class RaceConfiguration : IEntityTypeConfiguration<Race>
    {
        public void Configure(EntityTypeBuilder<Race> entity)
        {
            entity.HasKey(e => e.RaceID);

            entity.Property(e => e.RaceID)
                .UseIdentityColumn(1, 1);

            entity.Property(e => e.RaceTrailsCount)
                .IsRequired();

            entity.ToTable(t => t.HasCheckConstraint("CK_Races_RaceTrailsCount",
                "RaceTrailsCount > 0"));
        }
    }
}
