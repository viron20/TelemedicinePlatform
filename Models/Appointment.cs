using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TelemedicinePlatform.Models
{
    public enum AppointmentStatus
    {
        Pending,
        Approved,
        Completed,
        Cancelled,
        Rescheduled
    }

    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; } = null!;

        [Required]
        public int HealthWorkerId { get; set; }

        [ForeignKey("HealthWorkerId")]
        public virtual HealthWorker HealthWorker { get; set; } = null!;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Appointment Date")]
        public DateTime AppointmentDate { get; set; }

        [Required]
        [DataType(DataType.Time)]
        [Display(Name = "Appointment Time")]
        public TimeSpan AppointmentTime { get; set; }

        [Required]
        [Display(Name = "Status")]
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

        [Required]
        [StringLength(500)]
        [Display(Name = "Reason for Consultation")]
        public string Reason { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        [StringLength(500)]
        public string? CancellationReason { get; set; }

        [Display(Name = "Telemedicine Link")]
        public string? TelemedicineLink { get; set; }

        [Display(Name = "Is Telemedicine")]
        public bool IsTelemedicine { get; set; } = true;

        [NotMapped]
        public string AppointmentDateTime => $"{AppointmentDate:MMM dd, yyyy} at {AppointmentTime:hh\\:mm tt}";

        [NotMapped]
        public string StatusBadgeClass => Status switch
        {
            AppointmentStatus.Pending => "warning",
            AppointmentStatus.Approved => "info",
            AppointmentStatus.Completed => "success",
            AppointmentStatus.Cancelled => "danger",
            AppointmentStatus.Rescheduled => "secondary",
            _ => "light"
        };
    }
}