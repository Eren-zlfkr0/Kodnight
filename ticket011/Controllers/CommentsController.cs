using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ticket011.Data;
using ticket011.Models;

namespace ticket011.Controllers
{
    [Authorize]
    public class CommentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CommentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // POST: Comments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int ticketId, string content)
        {
            // Validate input
            if (ticketId <= 0)
            {
                TempData["Error"] = "Geçersiz ticket ID.";
                return RedirectToAction("Index", "Tickets");
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                TempData["Error"] = "Yorum içeriği boş olamaz.";
                return RedirectToAction("Details", "Tickets", new { id = ticketId });
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            // Check if ticket exists and user has access
            var ticket = await _context.Tickets
                .Include(t => t.CreatedBy)
                .Include(t => t.AssignedTo)
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
            {
                TempData["Error"] = "Ticket bulunamadı.";
                return RedirectToAction("Index", "Tickets");
            }

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            var isDepartment = await _userManager.IsInRoleAsync(user, "Department");
            var isSupport = await _userManager.IsInRoleAsync(user, "Support");
            var isStudent = await _userManager.IsInRoleAsync(user, "Student");

            // Authorization: 
            // - Admin: Can comment on any ticket
            // - Department: Can comment ONLY on tickets in their department
            // - Support: Can comment on assigned tickets OR open tickets from their department
            // - Student: Can ONLY comment on their own tickets (regardless of status)
            bool canComment = isAdmin || 
                             (isDepartment && ticket.DepartmentId == user.DepartmentId) || // Department can only comment on their department's tickets
                             (ticket.CreatedById == user.Id) || // Student can only comment on their own tickets
                             (isSupport && ticket.AssignedToId == user.Id) ||
                             (isSupport && ticket.DepartmentId == user.DepartmentId && ticket.Status == TicketStatus.Open);

            if (!canComment)
            {
                TempData["Error"] = "Bu ticket'a yorum eklemek için yetkiniz bulunmamaktadır.";
                return RedirectToAction("Details", "Tickets", new { id = ticketId });
            }

            // Create comment
            var comment = new Comment
            {
                TicketId = ticketId,
                Content = content.Trim(),
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow
            };

            _context.Add(comment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Yorumunuz başarıyla eklendi.";
            return RedirectToAction("Details", "Tickets", new { id = ticketId });
        }

        // POST: Comments/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _context.Comments
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            // Only admin or comment owner can delete
            if (!isAdmin && comment.UserId != user.Id)
            {
                return Forbid();
            }

            var ticketId = comment.TicketId;
            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Tickets", new { id = ticketId });
        }
    }
}

