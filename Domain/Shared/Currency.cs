using System.ComponentModel.DataAnnotations;

namespace Domain.Shared
{
    public class Currency
    {
        [Key]
        public int CurrencyId { get; set; }
        public required string CurrencyName { get; set; }
    }
}
