using Domain.UserExpenses;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.UserExpenses
{
    internal sealed class UserExpenseConfiguration : IEntityTypeConfiguration<UserExpense>
    {
        public void Configure(EntityTypeBuilder<UserExpense> builder)
        {
            builder.Property(u => u.ExpenseId)
                   .ValueGeneratedOnAdd()
                   .HasDefaultValueSql("NEWSEQUENTIALID()");

            builder.HasKey(u => u.ExpenseId);

            builder.HasOne<User>()
                   .WithMany()
                   .HasForeignKey(u=>u.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
