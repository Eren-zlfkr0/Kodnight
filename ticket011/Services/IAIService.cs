using ticket011.Models;

namespace ticket011.Services
{
    public interface IAIService
    {
        Task<AISuggestionResult> SuggestCategoryAndPriorityAsync(string description);
        Task<string> GenerateSummaryAsync(string description);
        Task<string> GenerateResponseDraftAsync(string ticketDescription, string? previousComments = null);
    }

    public class AISuggestionResult
    {
        public string? SuggestedCategory { get; set; }
        public Priority SuggestedPriority { get; set; }
        public string? Reasoning { get; set; }
    }
}

