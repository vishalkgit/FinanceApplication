using System.ComponentModel.DataAnnotations;

namespace FinanceApplication.Models
{
    public class Expense
    {
        [Key]
        public int Eid { get; set; }

        [Required]
        public string? Description { get; set; }

        [Required]
        [Range(0.01,double.MaxValue,ErrorMessage ="Amount needs to be greater than 0")]
        public double Amount { get; set; }

        [Required]
        public string Category { get; set; }

        public DateTime Date { get; set; }=DateTime
            .UtcNow;

    }
}
