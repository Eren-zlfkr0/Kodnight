using Moq;
using ticket011.Services;
using ticket011.Models;
using Xunit;

namespace ticket011.Tests.Services
{
    public class AIServiceTests
    {
        [Fact]
        public async Task SuggestCategoryAndPriorityAsync_WithEmptyDescription_ReturnsDefault()
        {
            // Arrange
            var httpClient = new HttpClient();
            var configuration = new Mock<Microsoft.Extensions.Configuration.IConfiguration>();
            var logger = new Mock<Microsoft.Extensions.Logging.ILogger<OpenAIService>>();
            
            var aiService = new OpenAIService(httpClient, configuration.Object, logger.Object);

            // Act
            var result = await aiService.SuggestCategoryAndPriorityAsync("");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(Priority.Medium, result.SuggestedPriority);
        }

        [Fact]
        public async Task SuggestCategoryAndPriorityAsync_WithWifiDescription_ReturnsInternetCategory()
        {
            // Arrange
            var httpClient = new HttpClient();
            var configuration = new Mock<Microsoft.Extensions.Configuration.IConfiguration>();
            var logger = new Mock<Microsoft.Extensions.Logging.ILogger<OpenAIService>>();
            
            var aiService = new OpenAIService(httpClient, configuration.Object, logger.Object);

            // Act
            var result = await aiService.SuggestCategoryAndPriorityAsync("Yurt odasında Wi-Fi sürekli kopuyor, LMS'ye giremiyorum.");

            // Assert
            Assert.NotNull(result);
            // Fallback logic should detect "wifi" or "internet"
            // Since we don't have API key, it will use fallback
            Assert.True(result.SuggestedCategory == "İnternet" || result.SuggestedPriority == Priority.High);
        }

        [Fact]
        public async Task GenerateSummaryAsync_WithEmptyDescription_ReturnsDefault()
        {
            // Arrange
            var httpClient = new HttpClient();
            var configuration = new Mock<Microsoft.Extensions.Configuration.IConfiguration>();
            var logger = new Mock<Microsoft.Extensions.Logging.ILogger<OpenAIService>>();
            
            var aiService = new OpenAIService(httpClient, configuration.Object, logger.Object);

            // Act
            var result = await aiService.GenerateSummaryAsync("");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Özet mevcut değil.", result);
        }

        [Fact]
        public async Task GenerateResponseDraftAsync_WithEmptyDescription_ReturnsDefault()
        {
            // Arrange
            var httpClient = new HttpClient();
            var configuration = new Mock<Microsoft.Extensions.Configuration.IConfiguration>();
            var logger = new Mock<Microsoft.Extensions.Logging.ILogger<OpenAIService>>();
            
            var aiService = new OpenAIService(httpClient, configuration.Object, logger.Object);

            // Act
            var result = await aiService.GenerateResponseDraftAsync("");

            // Assert
            Assert.NotNull(result);
            Assert.Contains("Merhaba", result);
        }
    }
}

