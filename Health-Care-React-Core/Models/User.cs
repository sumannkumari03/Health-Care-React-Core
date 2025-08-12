using System.ComponentModel.DataAnnotations;

namespace Health_Care_React_Core.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; }

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string Role { get; set; } // "Admin", "Doctor", "Receptionist", "Patient"

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
