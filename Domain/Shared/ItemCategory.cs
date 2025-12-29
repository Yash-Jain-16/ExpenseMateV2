using System.ComponentModel.DataAnnotations;

namespace Domain.Shared
{
    public class ItemCategory
    {
        [Key]
        public int CategoryId { get; set; }
        public required string CategoryName { get; set; }
    }
}
