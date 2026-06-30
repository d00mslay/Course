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
    internal class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> entity)
        {
            entity.HasKey(e => e.MembershipID);

            entity.Property(e => e.MembershipID)
                .UseIdentityColumn(1, 1);

            entity.Property(e => e.ParticipantsCount)
                .IsRequired();

            entity.ToTable(t => t.HasCheckConstraint("CK_Memberships_ParticipantsCount",
                "ParticipantsCount > 0"));
        }
    }
}
