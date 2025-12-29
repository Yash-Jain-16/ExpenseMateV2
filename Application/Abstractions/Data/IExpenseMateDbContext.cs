using Domain.GroupExpenses;
using Domain.Groups;
using Domain.Shared;
using Domain.UserExpenses;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.Data
{
    public interface IExpenseMateDbContext
    {
        DbSet<Domain.Users.User> UserProfile { get; set; }
        DbSet<UserCredential> UserCredential { get; set; }
        DbSet<UserExpense> UserExpense { get; set; }
        DbSet<Group> Group { get; set; }
        DbSet<GroupExpense> GroupExpense { get; set; }
        DbSet<GroupExpenseSplit> GroupExpenseSplit { get; set; }
        DbSet<Currency> Currency { get; set; }
        DbSet<ItemCategory> ItemCategory { get; set; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
