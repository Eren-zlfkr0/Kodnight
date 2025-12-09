using System.ComponentModel.DataAnnotations;

namespace ticket011.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        public TicketStatus Status { get; set; } = TicketStatus.Open;
        
        public Priority Priority { get; set; } = Priority.Medium;
        
        [StringLength(50)]
        public string? Category { get; set; }
        
        [Required(ErrorMessage = "Departman seçimi zorunludur")]
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
        
        public string CreatedById { get; set; } = string.Empty;
        public ApplicationUser CreatedBy { get; set; } = null!;
        
        public string? AssignedToId { get; set; }
        public ApplicationUser? AssignedTo { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
    
    public enum TicketStatus
    {
        Open,
        InProgress,
        Resolved,
        Closed
    }
    
    public enum Priority
    {
        Low,
        Medium,
        High
    }
}

