using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ticket011.Data;
using ticket011.Models;

namespace ticket011.Controllers
{
    [Authorize(Roles = "Department,Admin")]
    public class DepartmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DepartmentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Departments/AssignTicket/5
        public async Task<IActionResult> AssignTicket(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticket = await _context.Tickets
                .Include(t => t.Department)
                .Include(t => t.CreatedBy)
                .Include(t => t.AssignedTo)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            
            // Department users can only assign tickets from their department
            if (!isAdmin && ticket.DepartmentId != user.DepartmentId)
            {
                return Forbid();
            }

            // Get support users from the same department
            var supportUsers = await _userManager.GetUsersInRoleAsync("Support");
            var departmentSupportUsers = supportUsers
                .Where(u => u.DepartmentId == ticket.DepartmentId)
                .ToList();

            ViewBag.SupportUsers = new SelectList(departmentSupportUsers, "Id", "FullName", ticket.AssignedToId);
            return View(ticket);
        }

        // POST: Departments/AssignTicket/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignTicket(int id, string? assignedToId)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            
            if (!isAdmin && ticket.DepartmentId != user.DepartmentId)
            {
                return Forbid();
            }

            if (!string.IsNullOrEmpty(assignedToId))
            {
                var assignedUser = await _userManager.FindByIdAsync(assignedToId);
                if (assignedUser != null && await _userManager.IsInRoleAsync(assignedUser, "Support"))
                {
                    ticket.AssignedToId = assignedToId;
                    ticket.Status = TicketStatus.InProgress;
                    ticket.UpdatedAt = DateTime.UtcNow;
                }
            }
            else
            {
                ticket.AssignedToId = null;
            }

            _context.Update(ticket);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Tickets");
        }

        // GET: Departments/SupportUsers
        public async Task<IActionResult> SupportUsers()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            // Get all users and filter by role
            var allUsers = await _context.Users
                .Include(u => u.Department)
                .ToListAsync();

            var supportUsers = new List<ApplicationUser>();
            foreach (var u in allUsers)
            {
                if (await _userManager.IsInRoleAsync(u, "Support"))
                {
                    if (!isAdmin && user.DepartmentId.HasValue && u.DepartmentId != user.DepartmentId)
                    {
                        continue;
                    }
                    supportUsers.Add(u);
                }
            }

            return View(supportUsers);
        }

        // GET: Departments/WeeklyReport
        public async Task<IActionResult> WeeklyReport(string? supportUserId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            // Get all users and filter by role
            var allUsers = await _context.Users.ToListAsync();
            var supportUsers = new List<ApplicationUser>();
            foreach (var u in allUsers)
            {
                if (await _userManager.IsInRoleAsync(u, "Support"))
                {
                    if (!isAdmin && user.DepartmentId.HasValue && u.DepartmentId != user.DepartmentId)
                    {
                        continue;
                    }
                    supportUsers.Add(u);
                }
            }

            ViewBag.SupportUsers = new SelectList(supportUsers, "Id", "FullName", supportUserId);

            if (string.IsNullOrEmpty(supportUserId))
            {
                return View(new WeeklyReportViewModel());
            }

            var supportUser = await _userManager.FindByIdAsync(supportUserId);
            if (supportUser == null)
            {
                return NotFound();
            }

            // Check authorization
            if (!isAdmin && supportUser.DepartmentId != user.DepartmentId)
            {
                return Forbid();
            }

            // Calculate date range (last 7 days)
            var endDate = DateTime.UtcNow;
            var startDate = endDate.AddDays(-7);

            var tickets = await _context.Tickets
                .Where(t => t.AssignedToId == supportUserId && 
                           t.CreatedAt >= startDate)
                .Include(t => t.CreatedBy)
                .Include(t => t.Department)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            var completedTickets = tickets.Where(t => t.Status == TicketStatus.Resolved || t.Status == TicketStatus.Closed).ToList();
            var openTickets = tickets.Where(t => t.Status == TicketStatus.Open || t.Status == TicketStatus.InProgress).ToList();

            // Calculate response times (time from ticket creation to first update/assignment)
            var responseTimes = new List<double>();
            foreach (var ticket in tickets)
            {
                if (ticket.AssignedToId != null && ticket.UpdatedAt.HasValue)
                {
                    var responseTime = (ticket.UpdatedAt.Value - ticket.CreatedAt).TotalHours;
                    responseTimes.Add(responseTime);
                }
            }

            var resolutionTimes = completedTickets
                .Where(t => t.ResolvedAt.HasValue)
                .Select(t => (t.ResolvedAt!.Value - t.CreatedAt).TotalHours)
                .ToList();

            // Calculate response time for each ticket
            var ticketDetails = tickets.Select(t => new TicketDetailViewModel
            {
                TicketId = t.Id,
                Title = t.Title,
                Status = t.Status,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt,
                ResolvedAt = t.ResolvedAt,
                ResponseTimeHours = t.AssignedToId != null && t.UpdatedAt.HasValue 
                    ? (t.UpdatedAt.Value - t.CreatedAt).TotalHours 
                    : (double?)null,
                ResolutionTimeHours = t.ResolvedAt.HasValue 
                    ? (t.ResolvedAt.Value - t.CreatedAt).TotalHours 
                    : (double?)null
            }).ToList();

            var report = new WeeklyReportViewModel
            {
                SupportUser = supportUser,
                StartDate = startDate,
                EndDate = endDate,
                TotalTickets = tickets.Count,
                CompletedTickets = completedTickets.Count,
                OpenTickets = openTickets.Count,
                AverageResponseTime = responseTimes.Any() ? responseTimes.Average() : 0,
                AverageResolutionTime = resolutionTimes.Any() ? resolutionTimes.Average() : 0,
                ShortestResolutionTime = resolutionTimes.Any() ? resolutionTimes.Min() : 0,
                LongestResolutionTime = resolutionTimes.Any() ? resolutionTimes.Max() : 0,
                TicketDetails = ticketDetails
            };

            return View(report);
        }
    }

    public class WeeklyReportViewModel
    {
        public ApplicationUser? SupportUser { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalTickets { get; set; }
        public int CompletedTickets { get; set; }
        public int OpenTickets { get; set; }
        public double AverageResponseTime { get; set; } // hours
        public double AverageResolutionTime { get; set; } // hours
        public double ShortestResolutionTime { get; set; } // hours
        public double LongestResolutionTime { get; set; } // hours
        public List<TicketDetailViewModel> TicketDetails { get; set; } = new List<TicketDetailViewModel>();
    }

    public class TicketDetailViewModel
    {
        public int TicketId { get; set; }
        public string Title { get; set; } = string.Empty;
        public TicketStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public double? ResponseTimeHours { get; set; }
        public double? ResolutionTimeHours { get; set; }
    }
}

