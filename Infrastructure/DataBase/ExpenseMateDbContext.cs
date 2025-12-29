using Application.Abstractions.Data;
using Domain.GroupExpenses;
using Domain.Groups;
using Domain.Shared;
using Domain.UserExpenses;
using Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.DataBase
{
    public class ExpenseMateDbContext : DbContext,IExpenseMateDbContext
    {
        public ExpenseMateDbContext(DbContextOptions<ExpenseMateDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ExpenseMateDbContext).Assembly);
        }
        public DbSet<User> UserProfile { get; set; }
        public DbSet<UserCredential> UserCredential { get; set; }
        public DbSet<UserExpense> UserExpense { get; set; }
        public DbSet<Group> Group { get; set; }
        public DbSet<GroupExpense> GroupExpense { get; set; }
        public DbSet<GroupExpenseSplit> GroupExpenseSplit { get; set; }
        public DbSet<Currency> Currency { get; set; }
        public DbSet<ItemCategory> ItemCategory { get; set; }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {

            int result = await base.SaveChangesAsync(cancellationToken);

            return result;
        }

    }
}
