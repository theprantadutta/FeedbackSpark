using Xunit;
using Moq;
using Microsoft.Extensions.Configuration;
using FeedbackSpark.Core.Services;
using FeedbackSpark.Core.Interfaces;
using FeedbackSpark.Core.Entities;
using FeedbackSpark.Core.DTOs;

namespace FeedbackSpark.Tests;

public class AuthServiceTests
{
    private readonly Mock<IRepository<User>> _userRepositoryMock;
    private readonly Mock<IConfiguration> _configurationMock;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _userRepositoryMock = new Mock<IRepository<User>>();
        _configurationMock = new Mock<IConfiguration>();
        
        // Setup configuration mock
        _configurationMock.Setup(x => x["JWT:Secret"]).Returns("test-secret-key-that-is-long-enough-for-testing");
        
        _authService = new AuthService(_userRepositoryMock.Object, _configurationMock.Object);
    }

    [Fact]
    public async Task RegisterAsync_WithValidData_ShouldCreateUser()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Password = "password123"
        };

        _userRepositoryMock
            .Setup(x => x.GetFirstAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
            .ReturnsAsync((User?)null);

        _userRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<User>()))
            .ReturnsAsync((User user) => user);

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(request.Email, result.Email);
        Assert.NotEmpty(result.Token);
        Assert.Equal("Free", result.PlanType);
    }

    [Fact]
    public async Task RegisterAsync_WithExistingEmail_ShouldThrowException()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "existing@example.com",
            Password = "password123"
        };

        var existingUser = new User { Email = request.Email };
        _userRepositoryMock
            .Setup(x => x.GetFirstAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
            .ReturnsAsync(existingUser);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _authService.RegisterAsync(request));
    }

    [Fact]
    public void GenerateJwtToken_ShouldReturnValidToken()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var email = "test@example.com";

        // Act
        var token = _authService.GenerateJwtToken(userId, email);

        // Assert
        Assert.NotEmpty(token);
        Assert.Contains(".", token); // JWT tokens contain dots
    }
}
