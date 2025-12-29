using Domain.Users;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Domain.UserExpenses
{
    public class UserExpense
    {
        [Key]
        public Guid ExpenseId { get; set; }

        [ForeignKey("User")]
        public Guid UserId { get; set; }

        public required string ItemName { get; set; }

        [ForeignKey("ItemCategory")]
        public int ItemCategory { get; set; }

        public double Amount { get; set; }

        [ForeignKey("Currency")]
        public int CurrencyId { get; set; }

        public required string Comments { get; set; }

        public required string DateOfPurchase { get; set; }

        public DateTime DateAdded { get; set; }

        public DateTime DateChanged { get; set; }
    }
}
