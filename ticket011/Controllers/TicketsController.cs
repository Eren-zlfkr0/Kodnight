using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ticket011.Data;
using ticket011.Models;

namespace ticket011.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TicketsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Tickets
        public async Task<IActionResult> Index(string? statusFilter, string? departmentFilter, string? prioritySort)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            var isDepartment = await _userManager.IsInRoleAsync(user, "Department");
            var isSupport = await _userManager.IsInRoleAsync(user, "Support");
            var isStudent = await _userManager.IsInRoleAsync(user, "Student");

            IQueryable<Ticket> tickets = _context.Tickets
                .Include(t => t.Department)
                .Include(t => t.CreatedBy)
                .Include(t => t.AssignedTo);

            // Role-based filtering
            if (isStudent)
            {
                tickets = tickets.Where(t => t.CreatedById == user.Id);
            }
            else if (isSupport)
            {
                tickets = tickets.Where(t => t.AssignedToId == user.Id || 
                                           (t.DepartmentId == user.DepartmentId && t.Status == TicketStatus.Open));
            }
            else if (isDepartment)
            {
                tickets = tickets.Where(t => t.DepartmentId == user.DepartmentId);
            }
            // Admin sees all tickets

            // Apply filters
            if (!string.IsNullOrEmpty(statusFilter) && Enum.TryParse<TicketStatus>(statusFilter, out var status))
            {
                tickets = tickets.Where(t => t.Status == status);
            }

            if (!string.IsNullOrEmpty(departmentFilter) && int.TryParse(departmentFilter, out var deptId))
            {
                tickets = tickets.Where(t => t.DepartmentId == deptId);
            }

            // Apply sorting
            if (prioritySort == "high")
            {
                tickets = tickets.OrderByDescending(t => t.Priority);
            }
            else
            {
                tickets = tickets.OrderByDescending(t => t.CreatedAt);
            }

            ViewBag.StatusFilter = statusFilter;
            ViewBag.DepartmentFilter = departmentFilter;
            ViewBag.PrioritySort = prioritySort;
            ViewBag.Departments = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name", departmentFilter);
            ViewBag.Statuses = Enum.GetValues(typeof(TicketStatus)).Cast<TicketStatus>()
                .Select(s => new SelectListItem { Text = s.ToString(), Value = s.ToString() });

            return View(await tickets.ToListAsync());
        }

        // GET: Tickets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticket = await _context.Tickets
                .Include(t => t.Department)
                .Include(t => t.CreatedBy)
                .Include(t => t.AssignedTo)
                .Include(t => t.Comments)
                    .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (ticket == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            var isDepartment = await _userManager.IsInRoleAsync(user, "Department");
            var isSupport = await _userManager.IsInRoleAsync(user, "Support");

            // Authorization check
            // Support can view: tickets assigned to them OR open tickets from their department
            bool canView = isAdmin || 
                          isDepartment || 
                          ticket.CreatedById == user.Id ||
                          (isSupport && (ticket.AssignedToId == user.Id || 
                                        (ticket.DepartmentId == user.DepartmentId && ticket.Status == TicketStatus.Open)));

            if (!canView)
            {
                return Forbid();
            }

            return View(ticket);
        }

        // GET: Tickets/Create
        public async Task<IActionResult> Create()
        {
            var departments = await _context.Departments.ToListAsync();
            if (!departments.Any())
            {
                TempData["Error"] = "Sistemde henüz departman bulunmamaktadır. Lütfen yönetici ile iletişime geçin.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Departments = new SelectList(departments, "Id", "Name");
            return View(new CreateTicketViewModel());
        }

        // POST: Tickets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTicketViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            if (ModelState.IsValid)
            {
                try
                {
                    // Load department to set navigation property
                    var department = await _context.Departments.FindAsync(viewModel.DepartmentId);
                    if (department == null)
                    {
                        ModelState.AddModelError("DepartmentId", "Seçilen departman bulunamadı.");
                        ViewBag.Departments = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name", viewModel.DepartmentId);
                        return View(viewModel);
                    }

                    // Create a new ticket object manually to avoid navigation property validation issues
                    var ticket = new Ticket
                    {
                        Title = viewModel.Title,
                        Description = viewModel.Description,
                        DepartmentId = viewModel.DepartmentId,
                        Priority = viewModel.Priority,
                        Status = TicketStatus.Open,
                        CreatedAt = DateTime.UtcNow,
                        Department = department,
                        CreatedBy = user,
                        CreatedById = user.Id
                    };

                    _context.Add(ticket);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", $"Veritabanı hatası: {ex.Message}");
                    if (ex.InnerException != null)
                    {
                        ModelState.AddModelError("", $"Detay: {ex.InnerException.Message}");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Bir hata oluştu: {ex.Message}");
                }
            }

            ViewBag.Departments = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name", viewModel.DepartmentId);
            return View(viewModel);
        }

        // GET: Tickets/Edit/5
        [Authorize(Roles = "Admin,Support")]
        public async Task<IActionResult> Edit(int? id)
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
            var isSupport = await _userManager.IsInRoleAsync(user, "Support");

            // Support can only edit tickets assigned to them
            if (isSupport && ticket.AssignedToId != user.Id)
            {
                return Forbid();
            }

            ViewBag.Statuses = Enum.GetValues(typeof(TicketStatus)).Cast<TicketStatus>()
                .Select(s => new SelectListItem { Text = s.ToString(), Value = s.ToString(), Selected = s == ticket.Status });
            
            return View(ticket);
        }

        // POST: Tickets/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Support")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Status,Priority")] Ticket ticket)
        {
            if (id != ticket.Id)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var existingTicket = await _context.Tickets.FindAsync(id);
            if (existingTicket == null)
            {
                return NotFound();
            }

            var isSupport = await _userManager.IsInRoleAsync(user, "Support");
            if (isSupport && existingTicket.AssignedToId != user.Id)
            {
                return Forbid();
            }

            // Clear ModelState errors for fields not in the form
            ModelState.Remove("DepartmentId");
            ModelState.Remove("CreatedById");
            ModelState.Remove("Department");
            ModelState.Remove("CreatedBy");
            ModelState.Remove("AssignedTo");
            ModelState.Remove("Comments");

            if (ModelState.IsValid)
            {
                try
                {
                    existingTicket.Title = ticket.Title;
                    existingTicket.Description = ticket.Description;
                    existingTicket.Status = ticket.Status;
                    existingTicket.Priority = ticket.Priority;
                    existingTicket.UpdatedAt = DateTime.UtcNow;

                    if (ticket.Status == TicketStatus.Resolved && existingTicket.ResolvedAt == null)
                    {
                        existingTicket.ResolvedAt = DateTime.UtcNow;
                    }
                    if (ticket.Status == TicketStatus.Closed && existingTicket.ClosedAt == null)
                    {
                        existingTicket.ClosedAt = DateTime.UtcNow;
                    }

                    _context.Update(existingTicket);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Details), new { id = ticket.Id });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TicketExists(ticket.Id))
                    {
                        return NotFound();
                    }
                    ModelState.AddModelError("", "Bu kayıt başka bir kullanıcı tarafından güncellenmiş. Lütfen sayfayı yenileyip tekrar deneyin.");
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", $"Veritabanı hatası: {ex.Message}");
                    if (ex.InnerException != null)
                    {
                        ModelState.AddModelError("", $"Detay: {ex.InnerException.Message}");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Bir hata oluştu: {ex.Message}");
                }
            }

            ViewBag.Statuses = Enum.GetValues(typeof(TicketStatus)).Cast<TicketStatus>()
                .Select(s => new SelectListItem { Text = s.ToString(), Value = s.ToString(), Selected = s == ticket.Status });
            
            return View(existingTicket);
        }

        // POST: Tickets/ChangeStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Support")]
        public async Task<IActionResult> ChangeStatus(int id, TicketStatus newStatus)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            var isSupport = await _userManager.IsInRoleAsync(user, "Support");

            // Support can only change status of tickets assigned to them
            if (isSupport && ticket.AssignedToId != user.Id)
            {
                return Forbid();
            }

            ticket.Status = newStatus;
            ticket.UpdatedAt = DateTime.UtcNow;

            if (newStatus == TicketStatus.Resolved && ticket.ResolvedAt == null)
            {
                ticket.ResolvedAt = DateTime.UtcNow;
            }
            if (newStatus == TicketStatus.Closed && ticket.ClosedAt == null)
            {
                ticket.ClosedAt = DateTime.UtcNow;
            }

            _context.Update(ticket);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = ticket.Id });
        }

        private bool TicketExists(int id)
        {
            return _context.Tickets.Any(e => e.Id == id);
        }
    }
}
