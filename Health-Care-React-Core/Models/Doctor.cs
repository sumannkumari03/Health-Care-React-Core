using System.ComponentModel.DataAnnotations;

namespace Health_Care_React_Core.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(100)]
        public string Specialization { get; set; }

        [MaxLength(100)]
        public string Qualification { get; set; }

        [Phone]
        public string PhoneNumber { get; set; }

        public int UserId { get; set; }
       // public User User { get; set; }       

        //public ICollection<Appointment> Appointments { get; set; }
    }

}
