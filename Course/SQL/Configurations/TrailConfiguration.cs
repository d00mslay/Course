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
    internal class TrailConfiguration : IEntityTypeConfiguration<Trail>
    {
        public void Configure(EntityTypeBuilder<Trail> entity)
        {
            entity.HasKey(e => e.TrailID);

            entity.Property(e => e.TrailID)
                .UseIdentityColumn(1, 1);

            entity.Property(e => e.TrailDistance)
                .IsRequired();

            entity.Property(e => e.TrailDifficulty)
                .IsRequired()
                .HasMaxLength(7);

            entity.ToTable(t => t.HasCheckConstraint("CK_Trails_TrailDifficulty",
                "TrailDifficulty IN ('красный', 'желтый', 'зеленый')"));
        }
    }
}
