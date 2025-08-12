using System.ComponentModel.DataAnnotations;

namespace Health_Care_React_Core.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [MaxLength(10)]
        public string Gender { get; set; }

        [Phone]
        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        public string MedicalHistory { get; set; }

        public int? UserId { get; set; }
        //public User User { get; set; }

        //public ICollection<Appointment> Appointments { get; set; }

        //public ICollection<Invoice> Invoices { get; set; }
    }
}
