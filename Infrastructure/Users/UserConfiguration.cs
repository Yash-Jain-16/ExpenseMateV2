using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Drawing;
using System.Runtime.Intrinsics.X86;

namespace Infrastructure.Users
{
    internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            //Use server - side NEWSEQUENTIALID() for SQL Server
            builder.Property(u => u.UserId)
                   .ValueGeneratedOnAdd()
                   .HasDefaultValueSql("NEWSEQUENTIALID()");

            builder.HasKey(u => u.UserId);

            builder.HasOne(u => u.UserCredential)
                   .WithOne()
                   .HasForeignKey<UserCredential>(uc => uc.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(u => u.UserExpenses)
                   .WithOne()
                   .HasForeignKey(ue => ue.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
