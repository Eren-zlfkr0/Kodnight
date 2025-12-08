using ticket011.Models;

namespace ticket011.Helpers
{
    public static class EnumHelper
    {
        public static string GetStatusDisplayName(TicketStatus status)
        {
            return status switch
            {
                TicketStatus.Open => "Açık",
                TicketStatus.InProgress => "İşlemde",
                TicketStatus.Resolved => "Çözüldü",
                TicketStatus.Closed => "Kapatıldı",
                _ => status.ToString()
            };
        }

        public static string GetPriorityDisplayName(Priority priority)
        {
            return priority switch
            {
                Priority.Low => "Düşük",
                Priority.Medium => "Orta",
                Priority.High => "Yüksek",
                _ => priority.ToString()
            };
        }
    }
}

