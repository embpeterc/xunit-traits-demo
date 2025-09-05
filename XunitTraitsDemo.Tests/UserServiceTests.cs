using Xunit;
using XunitTraitsDemo.Core;

namespace XunitTraitsDemo.Tests;

public class UserServiceTests
{
    private readonly UserService _userService = new();

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "High")]
    [Trait("Feature", "UserManagement")]
    public void CreateUser_ValidData_ReturnsUser()
    {
        var user = _userService.CreateUser("John Doe", "john.doe@example.com");
        
        Assert.NotNull(user);
        Assert.Equal("John Doe", user.Name);
        Assert.Equal("john.doe@example.com", user.Email);
        Assert.True(user.IsActive);
        Assert.True(user.Id > 0);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "High")]
    [Trait("Feature", "UserManagement")]
    [Trait("Type", "Validation")]
    public void CreateUser_EmptyName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => 
            _userService.CreateUser("", "test@example.com"));
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "High")]
    [Trait("Feature", "UserManagement")]
    [Trait("Type", "Validation")]
    public void CreateUser_InvalidEmail_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => 
            _userService.CreateUser("John Doe", "invalid-email"));
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Medium")]
    [Trait("Feature", "UserManagement")]
    public void GetUserById_ExistingUser_ReturnsUser()
    {
        var createdUser = _userService.CreateUser("Jane Smith", "jane@example.com");
        
        var retrievedUser = _userService.GetUserById(createdUser.Id);
        
        Assert.NotNull(retrievedUser);
        Assert.Equal(createdUser.Id, retrievedUser.Id);
        Assert.Equal(createdUser.Name, retrievedUser.Name);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Medium")]
    [Trait("Feature", "UserManagement")]
    public void GetUserById_NonExistentUser_ReturnsNull()
    {
        var user = _userService.GetUserById(999);
        
        Assert.Null(user);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Medium")]
    [Trait("Feature", "UserManagement")]
    public void GetActiveUsers_ReturnsOnlyActiveUsers()
    {
        var user1 = _userService.CreateUser("Active User", "active@example.com");
        var user2 = _userService.CreateUser("Inactive User", "inactive@example.com");
        
        _userService.DeactivateUser(user2.Id);
        
        var activeUsers = _userService.GetActiveUsers().ToList();
        
        Assert.Single(activeUsers);
        Assert.Equal(user1.Id, activeUsers.First().Id);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Low")]
    [Trait("Feature", "UserManagement")]
    public void DeactivateUser_ExistingUser_SetsIsActiveFalse()
    {
        var user = _userService.CreateUser("Test User", "test@example.com");
        
        _userService.DeactivateUser(user.Id);
        
        var retrievedUser = _userService.GetUserById(user.Id);
        Assert.NotNull(retrievedUser);
        Assert.False(retrievedUser.IsActive);
    }
}