using System.ComponentModel.DataAnnotations;

namespace ticket011.Models
{
    public class CreateTicketViewModel
    {
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur")]
        public string Description { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir departman seçiniz")]
        public int? DepartmentId { get; set; }

        public Priority Priority { get; set; } = Priority.Medium;

        // Category field
        [StringLength(50)]
        public string? Category { get; set; }

        // AI suggestions
        public string? SuggestedCategory { get; set; }
        public string? SuggestionReasoning { get; set; }
    }
}

