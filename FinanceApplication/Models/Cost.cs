
using System.ComponentModel.DataAnnotations;

namespace FinanceApplication.Models
{
    public class Cost
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        public Double Amount { get; set; }

    }
}
