using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using ticket011.Controllers;
using ticket011.Data;
using ticket011.Models;
using ticket011.Services;
using Xunit;

namespace ticket011.Tests.Controllers
{
    public class TicketsControllerTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task Create_WithValidModel_CreatesTicket()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var userManager = new Mock<UserManager<ApplicationUser>>(
                Mock.Of<IUserStore<ApplicationUser>>(),
                null, null, null, null, null, null, null, null);
            
            var aiService = new Mock<IAIService>();
            var notificationService = new Mock<INotificationService>();
            var logger = new Mock<ILogger<TicketsController>>();

            // Add a department
            var department = new Department { Id = 1, Name = "IT" };
            context.Departments.Add(department);
            await context.SaveChangesAsync();

            var controller = new TicketsController(
                context,
                userManager.Object,
                aiService.Object,
                notificationService.Object,
                logger.Object);

            var viewModel = new CreateTicketViewModel
            {
                Title = "Test Ticket",
                Description = "Test description",
                DepartmentId = 1,
                Priority = Priority.Medium
            };

            var user = new ApplicationUser { Id = "test-user", Email = "test@test.com", FullName = "Test User" };
            userManager.Setup(x => x.GetUserAsync(It.IsAny<System.Security.Claims.ClaimsPrincipal>()))
                .ReturnsAsync(user);

            // Act
            var result = await controller.Create(viewModel);

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
            
            var ticket = await context.Tickets.FirstOrDefaultAsync();
            Assert.NotNull(ticket);
            Assert.Equal("Test Ticket", ticket.Title);
        }

        [Fact]
        public async Task GetAISuggestions_WithDescription_ReturnsJson()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var userManager = new Mock<UserManager<ApplicationUser>>(
                Mock.Of<IUserStore<ApplicationUser>>(),
                null, null, null, null, null, null, null, null);
            
            var aiService = new Mock<IAIService>();
            aiService.Setup(x => x.SuggestCategoryAndPriorityAsync(It.IsAny<string>()))
                .ReturnsAsync(new AISuggestionResult
                {
                    SuggestedCategory = "İnternet",
                    SuggestedPriority = Priority.High,
                    Reasoning = "Wi-Fi sorunu tespit edildi"
                });

            var notificationService = new Mock<INotificationService>();
            var logger = new Mock<ILogger<TicketsController>>();

            var controller = new TicketsController(
                context,
                userManager.Object,
                aiService.Object,
                notificationService.Object,
                logger.Object);

            // Act
            var result = await controller.GetAISuggestions("Wi-Fi sorunu var");

            // Assert
            var jsonResult = Assert.IsType<JsonResult>(result);
            var data = jsonResult.Value as dynamic;
            Assert.NotNull(data);
        }
    }
}

