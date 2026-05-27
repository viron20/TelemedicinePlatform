namespace TelemedicinePlatform.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task SendAppointmentConfirmationAsync(string toEmail, string patientName, DateTime appointmentDate, string healthWorkerName);
        Task SendAppointmentReminderAsync(string toEmail, string patientName, DateTime appointmentDate, string telemedicineLink);
    }
}