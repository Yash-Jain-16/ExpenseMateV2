using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.GroupExpenses
{
    public class GroupExpense
    {
        [Key]
        public Guid ExpenseId { get; set; }

        [ForeignKey("Group")]
        public Guid GroupId { get; set; }

        [ForeignKey("User")]
        public Guid UserId { get; set; }

        public required string ItemName { get; set; }

        [ForeignKey("ItemCategory")]
        public required int ItemCategory { get; set; }

        public required int Amount { get; set; }

        public required int SplitStrategyId { get; set; }

        [ForeignKey("Currency")]
        public required int CurrencyId { get; set; }

        public required string Comments { get; set; }

        public DateTime DateAdded { get; set; }

        public DateTime DateChanged { get; set; }

        public GroupExpenseSplit? GroupExpenseSplit { get; set; }
    }
}
