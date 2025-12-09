using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ticket011.Data;
using ticket011.Models;
using ticket011.Services;

namespace ticket011.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAIService _aiService;
        private readonly INotificationService _notificationService;
        private readonly ILogger<TicketsController> _logger;

        public TicketsController(
            ApplicationDbContext context, 
            UserManager<ApplicationUser> userManager,
            IAIService aiService,
            INotificationService notificationService,
            ILogger<TicketsController> logger)
        {
            _context = context;
            _userManager = userManager;
            _aiService = aiService;
            _notificationService = notificationService;
            _logger = logger;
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
                .Select(s => new SelectListItem { Text = Helpers.EnumHelper.GetStatusDisplayName(s), Value = s.ToString() });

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

            // Generate AI summary and response draft for support users
            string? aiSummary = null;
            string? aiResponseDraft = null;
            
            if (isSupport || isAdmin || isDepartment)
            {
                try
                {
                    _logger.LogInformation("Generating AI summary for ticket {TicketId}", ticket.Id);
                    aiSummary = await _aiService.GenerateSummaryAsync(ticket.Description);
                    
                    var previousComments = string.Join("\n", ticket.Comments.OrderBy(c => c.CreatedAt).Select(c => $"{c.User.FullName}: {c.Content}"));
                    _logger.LogInformation("Generating AI response draft for ticket {TicketId}", ticket.Id);
                    aiResponseDraft = await _aiService.GenerateResponseDraftAsync(ticket.Description, previousComments);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error generating AI content for ticket {TicketId}", ticket.Id);
                    // Continue without AI content
                }
            }

            ViewBag.AISummary = aiSummary;
            ViewBag.AIResponseDraft = aiResponseDraft;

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

        // POST: Tickets/GetAISuggestions
        [HttpPost]
        public async Task<IActionResult> GetAISuggestions([FromBody] string description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                return Json(new { success = false, message = "Açıklama boş olamaz" });
            }

            try
            {
                _logger.LogInformation("AI suggestion requested for description length: {Length}", description.Length);
                var suggestion = await _aiService.SuggestCategoryAndPriorityAsync(description);
                
                return Json(new
                {
                    success = true,
                    category = suggestion.SuggestedCategory,
                    priority = suggestion.SuggestedPriority.ToString(),
                    reasoning = suggestion.Reasoning
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting AI suggestions");
                return Json(new { success = false, message = "AI önerisi alınırken hata oluştu" });
            }
        }

        // POST: Tickets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTicketViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            // Get AI suggestion for category and priority
            if (!string.IsNullOrWhiteSpace(viewModel.Description))
            {
                try
                {
                    var suggestion = await _aiService.SuggestCategoryAndPriorityAsync(viewModel.Description);
                    viewModel.SuggestedCategory = suggestion.SuggestedCategory;
                    
                    // Auto-apply category if not set
                    if (string.IsNullOrWhiteSpace(viewModel.Category) && !string.IsNullOrWhiteSpace(suggestion.SuggestedCategory))
                    {
                        viewModel.Category = suggestion.SuggestedCategory;
                    }
                    
                    // Auto-apply priority if still default
                    if (viewModel.Priority == Priority.Medium)
                    {
                        viewModel.Priority = suggestion.SuggestedPriority;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "AI suggestion failed during ticket creation, continuing without it");
                }
            }

            // Auto-generate title if not provided
            if (string.IsNullOrWhiteSpace(viewModel.Title) && !string.IsNullOrWhiteSpace(viewModel.Description))
            {
                viewModel.Title = viewModel.Description.Length > 50 
                    ? viewModel.Description.Substring(0, 50) + "..." 
                    : viewModel.Description;
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(viewModel.Description))
            {
                ModelState.AddModelError("Description", "Açıklama zorunludur");
            }

            if (!viewModel.DepartmentId.HasValue)
            {
                ModelState.AddModelError("DepartmentId", "Departman seçimi zorunludur");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _logger.LogInformation("Creating new ticket by user {UserId}", user.Id);

                    // Load department to set navigation property
                    var department = await _context.Departments.FindAsync(viewModel.DepartmentId!.Value);
                    if (department == null)
                    {
                        ModelState.AddModelError("DepartmentId", "Seçilen departman bulunamadı.");
                        ViewBag.Departments = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name", viewModel.DepartmentId);
                        return View(viewModel);
                    }

                    // Create a new ticket object manually to avoid navigation property validation issues
                    var ticket = new Ticket
                    {
                        Title = viewModel.Title ?? "Başlıksız Ticket",
                        Description = viewModel.Description,
                        DepartmentId = viewModel.DepartmentId.Value,
                        Priority = viewModel.Priority,
                        Category = viewModel.Category,
                        Status = TicketStatus.Open,
                        CreatedAt = DateTime.UtcNow,
                        Department = department,
                        CreatedBy = user,
                        CreatedById = user.Id
                    };

                    _context.Add(ticket);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Ticket created successfully. Ticket ID: {TicketId}", ticket.Id);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    _logger.LogError(ex, "Database error while creating ticket");
                    ModelState.AddModelError("", $"Veritabanı hatası: {ex.Message}");
                    if (ex.InnerException != null)
                    {
                        ModelState.AddModelError("", $"Detay: {ex.InnerException.Message}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating ticket");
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
                .Select(s => new SelectListItem { Text = Helpers.EnumHelper.GetStatusDisplayName(s), Value = s.ToString(), Selected = s == ticket.Status });
            
            return View(ticket);
        }

        // POST: Tickets/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Support")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Category,Status,Priority")] Ticket ticket)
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
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                try
                {
                    var wasResolved = existingTicket.Status == TicketStatus.Resolved;
                    
                    existingTicket.Title = ticket.Title;
                    existingTicket.Description = ticket.Description;
                    existingTicket.Category = ticket.Category;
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

                    // Send notification if ticket was just resolved
                    if (ticket.Status == TicketStatus.Resolved && !wasResolved)
                    {
                        _logger.LogInformation("Ticket {TicketId} resolved, sending notification", ticket.Id);
                        try
                        {
                            // Load related entities for notification
                            await _context.Entry(existingTicket).Reference(t => t.Department).LoadAsync();
                            await _context.Entry(existingTicket).Reference(t => t.CreatedBy).LoadAsync();
                            if (existingTicket.AssignedToId != null)
                            {
                                await _context.Entry(existingTicket).Reference(t => t.AssignedTo).LoadAsync();
                            }
                            
                            var recipientEmail = existingTicket.CreatedBy?.Email;
                            await _notificationService.SendTicketResolvedNotificationAsync(existingTicket, recipientEmail);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to send notification for ticket {TicketId}", ticket.Id);
                            // Don't fail the request if notification fails
                        }
                    }

                    _logger.LogInformation("Ticket {TicketId} updated successfully", ticket.Id);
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
                .Select(s => new SelectListItem { Text = Helpers.EnumHelper.GetStatusDisplayName(s), Value = s.ToString(), Selected = s == ticket.Status });
            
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

            var wasResolved = ticket.Status == TicketStatus.Resolved;
            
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

            // Send notification if ticket was just resolved
            if (newStatus == TicketStatus.Resolved && !wasResolved)
            {
                _logger.LogInformation("Ticket {TicketId} resolved via ChangeStatus, sending notification", ticket.Id);
                try
                {
                    // Load related entities for notification
                    await _context.Entry(ticket).Reference(t => t.Department).LoadAsync();
                    await _context.Entry(ticket).Reference(t => t.CreatedBy).LoadAsync();
                    if (ticket.AssignedToId != null)
                    {
                        await _context.Entry(ticket).Reference(t => t.AssignedTo).LoadAsync();
                    }
                    
                    var recipientEmail = ticket.CreatedBy?.Email;
                    await _notificationService.SendTicketResolvedNotificationAsync(ticket, recipientEmail);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send notification for ticket {TicketId}", ticket.Id);
                    // Don't fail the request if notification fails
                }
            }

            return RedirectToAction("Details", new { id = ticket.Id });
        }

        private bool TicketExists(int id)
        {
            return _context.Tickets.Any(e => e.Id == id);
        }
    }
}
