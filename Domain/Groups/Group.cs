using Domain.GroupExpenses;
using Domain.Users;
using System.ComponentModel.DataAnnotations;


namespace Domain.Groups
{
    public class Group
    {
        [Key]
        public Guid GroupId { get; set; }

        public required string GroupName { get; set; }

        public bool IsSettled { get; set; }

        public int AddedByUserId { get; set; }

        public DateTime DateAdded { get; set; }

        public DateTime DateChanged { get; set; }

        public ICollection<User>? Users { get; set; }

        public ICollection<GroupExpense>? GroupExpenses { get; set; }
    }
}
