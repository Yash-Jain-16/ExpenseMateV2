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
    internal sealed class GroupExpenseConfiguration : IEntityTypeConfiguration<GroupExpense>
    {
        public void Configure(EntityTypeBuilder<GroupExpense> builder)
        {

            builder.Property(ge => ge.ExpenseId)
                   .ValueGeneratedOnAdd()
                   .HasDefaultValueSql("NEWSEQUENTIALID()");

            builder.HasKey(ge => ge.ExpenseId);

            builder.HasOne<Group>()
                   .WithMany(g => g.GroupExpenses)
                   .HasForeignKey(ge => ge.GroupId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<User>()
                   .WithMany()
                   .HasForeignKey(ge => ge.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ge => ge.GroupExpenseSplit)
                   .WithOne()
                   .HasForeignKey<GroupExpenseSplit>(ges => ges.ExpenseId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
