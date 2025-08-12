using System.ComponentModel.DataAnnotations;

namespace Health_Care_React_Core.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        public string Status { get; set; } = "Scheduled"; // Scheduled, Completed, Cancelled

        public int PatientId { get; set; }
        //public Patient Patient { get; set; }

        public int DoctorId { get; set; }
        //public Doctor Doctor { get; set; }

        public string Notes { get; set; }
    }
}
