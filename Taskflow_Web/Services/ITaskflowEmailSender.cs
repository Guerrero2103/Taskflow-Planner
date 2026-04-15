namespace Taskflow_Web.Services;

/// <summary>Eigen e-mailabstractie (Identity gebruikt generieke IEmailSender; wij houden één simpele contract voor bevestigingsmails).</summary>
public interface ITaskflowEmailSender
{
    Task SendEmailAsync(string email, string subject, string htmlMessage);
}
