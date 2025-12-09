using ticket011.Models;

namespace ticket011.Services
{
    public interface INotificationService
    {
        Task<bool> SendTicketResolvedNotificationAsync(Ticket ticket, string? recipientEmail = null);
    }
}

