using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.GroupExpenses
{
    public class GroupExpenseSplit
    {
        [Key]
        public Guid GESID { get; set; }

        [Key]
        [ForeignKey("Group")]
        public Guid GroupId { get; set; }

        [ForeignKey("GroupExpense")]
        public Guid ExpenseId { get; set; }

        [ForeignKey("User")]
        public Guid LenderId { get; set; }

        [ForeignKey("User")]
        public Guid BorrowerId { get; set; }

        public float Amount { get; set; }

        public bool IsSettled { get; set; }

        public DateTime DateAdded { get; set; }

    }
}
