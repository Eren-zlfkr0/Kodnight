namespace ticket011.Services
{
    public interface INotificationService
    {
        Task<bool> SendTicketResolvedNotificationAsync(int ticketId, string title, string description, string status, string? recipientEmail = null);
    }
}

