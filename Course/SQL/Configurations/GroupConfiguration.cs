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
    internal class GroupConfiguration : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> entity)
        {
            entity.HasKey(e => e.GroupID);

            entity.Property(e => e.GroupID)
                .UseIdentityColumn(1, 1);

            entity.HasOne(e => e.Participant)
                .WithMany(p => p.Groups)
                .HasForeignKey(e => e.ParticipantID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Membership)
                .WithMany(m => m.Groups)
                .HasForeignKey(e => e.MembershipID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
