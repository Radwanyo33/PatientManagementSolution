using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace PatientManagementSolution.Models
{
    public class PatientModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? patientId { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "Patient full name is required")]
        public string? patientName { get; set; }
        [Required(ErrorMessage = "Provide your age")]
        public int patientAge { get; set; }
        [Required(ErrorMessage ="Gender needed to be provided")]
        public string? patientGender { get; set; }
        [RegularExpression(@"^01[3-9]\d{8}$", ErrorMessage = "Invalid mobile number format")]
        public string? patientMobileNumber { get; set; }

        public DateTime createdAt { get; set; } = DateTime.UtcNow;
        public DateTime updatedAt { get; set; } = DateTime.UtcNow;
    }
}
