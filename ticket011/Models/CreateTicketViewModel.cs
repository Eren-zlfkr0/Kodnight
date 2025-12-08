using System.ComponentModel.DataAnnotations;

namespace ticket011.Models
{
    public class CreateTicketViewModel
    {
        [Required(ErrorMessage = "Başlık zorunludur")]
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama zorunludur")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Departman seçimi zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir departman seçiniz")]
        public int DepartmentId { get; set; }

        public Priority Priority { get; set; } = Priority.Medium;
    }
}

