using Microsoft.AspNetCore.Identity;

namespace ticket011.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? StudentNumber { get; set; }
        public string? FullName { get; set; }
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }
        public ICollection<Ticket> CreatedTickets { get; set; } = new List<Ticket>();
        public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}

