using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Health_Care_React_Core.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Column(TypeName = "decimal(18,4)")]
        public decimal Amount { get; set; } = decimal.MaxValue;

        public string PaymentMethod { get; set; } // Cash, Card, UPI, Insurance, etc.

        public int PatientId { get; set; }
        //public Patient Patient { get; set; }

        public string Description { get; set; }

        public bool IsPaid { get; set; } = false;
    }

}
