using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Groups
{
    public class GroupMember
    {
        [Key]
        [ForeignKey("User")]
        public Guid UserId { get; set; }

        [Key]
        [ForeignKey("Group")]
        public Guid GroupId { get; set; }
    }
}
