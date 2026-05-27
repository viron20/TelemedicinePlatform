using Microsoft.Extensions.Logging;

namespace TelemedicinePlatform.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            // For now, just log the email (to avoid SMTP configuration issues)
            _logger.LogInformation($"EMAIL TO: {toEmail}, SUBJECT: {subject}, BODY: {body}");
            await Task.CompletedTask;
        }

        public async Task SendAppointmentConfirmationAsync(string toEmail, string patientName, DateTime appointmentDate, string healthWorkerName)
        {
            var subject = "Appointment Confirmation - Telemedicine Platform";
            var body = $@"
                <div style='font-family: Arial, sans-serif;'>
                    <h2>Appointment Confirmation</h2>
                    <p>Dear {patientName},</p>
                    <p>Your telemedicine appointment has been confirmed with:</p>
                    <ul>
                        <li><strong>Health Worker:</strong> {healthWorkerName}</li>
                        <li><strong>Date:</strong> {appointmentDate:MMMM dd, yyyy}</li>
                        <li><strong>Time:</strong> {appointmentDate:hh:mm tt}</li>
                    </ul>
                    <p>Thank you for using our telemedicine platform!</p>
                </div>";
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendAppointmentReminderAsync(string toEmail, string patientName, DateTime appointmentDate, string telemedicineLink)
        {
            var subject = "Appointment Reminder - Telemedicine Platform";
            var body = $@"
                <div style='font-family: Arial, sans-serif;'>
                    <h2>Appointment Reminder</h2>
                    <p>Dear {patientName},</p>
                    <p>This is a reminder for your upcoming telemedicine appointment:</p>
                    <ul>
                        <li><strong>Date:</strong> {appointmentDate:MMMM dd, yyyy}</li>
                        <li><strong>Time:</strong> {appointmentDate:hh:mm tt}</li>
                    </ul>
                    <p><a href='{telemedicineLink}'>Click here to join your consultation</a></p>
                    <p>Please join 5 minutes before your scheduled time.</p>
                </div>";
            await SendEmailAsync(toEmail, subject, body);
        }
    }
}