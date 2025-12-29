using Domain.Groups;
using Domain.UserExpenses;
using System.ComponentModel.DataAnnotations;

namespace Domain.Users
{
    public class User
    {
        public required Guid UserId { get; set; }
        public required string UserName { get; set; }

        [EmailAddress]
        public required string EmailId { get; set; }

        [Phone]
        public required string PhoneNo { get; set; }

        public required DateTime DateOfBirth { get; set; }

        public DateTime DateAdded { get; set; }

        public DateTime DateChanged { get; set; }

        public UserCredential? UserCredential { get; set; }

        public IList<UserExpense>? UserExpenses { get; set; }

        public IList<Group>? Groups { get; set; }
    }
}
