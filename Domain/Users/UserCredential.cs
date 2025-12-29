using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Domain.Users
{
    public class UserCredential
    {
        [ForeignKey("User")]
        public Guid UserId { get; set; }

        [Key]
        [EmailAddress]
        public string EmailId { get; set; } = string.Empty;

        [PasswordPropertyText]
        public string Password { get; set; } = string.Empty;

        public DateTime DateAdded { get; set; }

        public DateTime DateChanged { get; set; }
    }
}
