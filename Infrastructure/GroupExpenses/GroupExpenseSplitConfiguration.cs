using Domain.GroupExpenses;
using Domain.Groups;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.GroupExpenses
{
    internal sealed class GroupExpenseSplitConfiguration : IEntityTypeConfiguration<GroupExpenseSplit>
    {
        public void Configure(EntityTypeBuilder<GroupExpenseSplit> builder)
        {
            builder.HasKey(ges => ges.GESID);

            builder.Property(g => g.GESID)
                   .ValueGeneratedOnAdd()
                   .HasDefaultValueSql("NEWSEQUENTIALID()");

            builder.HasOne<Group>()
                   .WithMany()
                   .HasForeignKey(ges => ges.GroupId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<User>()
                   .WithMany()
                   .HasForeignKey(ges => ges.LenderId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<User>()
                     .WithMany()
                     .HasForeignKey(ges => ges.BorrowerId)
                     .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
