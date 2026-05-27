using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TelemedicinePlatform.Models
{
    public class ConsultationRecord
    {
        [Key]
        public int ConsultationId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; } = null!;

        [Required]
        public int HealthWorkerId { get; set; }

        [ForeignKey("HealthWorkerId")]
        public virtual HealthWorker HealthWorker { get; set; } = null!;

        [Required]
        [StringLength(500)]
        public string Diagnosis { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Prescription { get; set; }

        [StringLength(2000)]
        [Display(Name = "Consultation Notes")]
        public string? ConsultationNotes { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Consultation Date")]
        public DateTime ConsultationDate { get; set; } = DateTime.UtcNow;

        [DataType(DataType.Date)]
        [Display(Name = "Follow-up Date")]
        public DateTime? FollowUpDate { get; set; }

        [StringLength(100)]
        public string? BloodPressure { get; set; }

        public double? Temperature { get; set; }

        public int? HeartRate { get; set; }

        [StringLength(500)]
        public string? LabResults { get; set; }

        [Display(Name = "Is Follow-up Required")]
        public bool IsFollowUpRequired { get; set; }

        [Display(Name = "Consultation PDF URL")]
        public string? ConsultationPdfUrl { get; set; }

        // Navigation property for appointment
        public int? AppointmentId { get; set; }

        [ForeignKey("AppointmentId")]
        public virtual Appointment? Appointment { get; set; }
    }
}