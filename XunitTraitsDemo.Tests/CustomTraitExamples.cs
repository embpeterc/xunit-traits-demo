using Xunit;
using XunitTraitsDemo.Core;

namespace XunitTraitsDemo.Tests;

public class CustomTraitExamples
{
    private readonly Calculator _calculator = new();
    private readonly UserService _userService = new();

    [Fact]
    [BugTrait(12345)]
    [OwnerTrait("john.doe")]
    [Trait("Category", "BugFix")]
    [Trait("Priority", "Critical")]
    public void Calculator_DivideByZero_FixedBug12345()
    {
        var exception = Assert.Throws<DivideByZeroException>(() => _calculator.Divide(10, 0));
        Assert.NotNull(exception.Message);
    }

    [Fact]
    [OwnerTrait("jane.smith")]
    [PerformanceTest(1000)]
    [Trait("Category", "Performance")]
    [Trait("Type", "Benchmark")]
    public void UserService_CreateManyUsers_CompletesWithinTimeout()
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        
        for (int i = 0; i < 100; i++)
        {
            _userService.CreateUser($"User{i}", $"user{i}@example.com");
        }
        
        stopwatch.Stop();
        Assert.True(stopwatch.ElapsedMilliseconds < 1000, 
            $"Operation took {stopwatch.ElapsedMilliseconds}ms, expected < 1000ms");
    }

    [Fact]
    [DatabaseTest("SqlServer")]
    [RequiresEnvironment("Integration")]
    [OwnerTrait("database.team")]
    [Trait("Category", "Integration")]
    [Trait("Priority", "Medium")]
    public void DatabaseConnection_SqlServer_ConnectsSuccessfully()
    {
        // This would normally test actual database connectivity
        // For demo purposes, we'll just simulate
        var connectionString = "Server=localhost;Database=TestDb;Integrated Security=true";
        
        Assert.NotNull(connectionString);
        Assert.Contains("Server=localhost", connectionString);
    }

    [Fact]
    [DatabaseTest("PostgreSQL")]
    [RequiresEnvironment("Development")]
    [OwnerTrait("dev.team")]
    [Trait("Category", "Integration")]
    [Trait("Feature", "MultiDatabase")]
    public void DatabaseConnection_PostgreSQL_ConnectsSuccessfully()
    {
        // Demo test for PostgreSQL connectivity
        var connectionString = "Host=localhost;Database=testdb;Username=testuser;Password=testpass";
        
        Assert.NotNull(connectionString);
        Assert.Contains("Host=localhost", connectionString);
    }

    [Fact]
    [BugTrait(67890)]
    [OwnerTrait("security.team")]
    [RequiresEnvironment("Staging")]
    [Trait("Category", "Security")]
    [Trait("Priority", "High")]
    [Trait("Type", "Validation")]
    public void UserService_EmailValidation_RejectsInvalidEmails()
    {
        var invalidEmails = new[] { "invalid", "@domain.com", "user@", "user space@domain.com" };
        
        foreach (var email in invalidEmails)
        {
            Assert.Throws<ArgumentException>(() => 
                _userService.CreateUser("Test User", email));
        }
    }

    [Theory]
    [InlineData(1, 1, 2)]
    [InlineData(5, 5, 10)]
    [InlineData(-1, 1, 0)]
    [OwnerTrait("math.team")]
    [PerformanceTest(100)]
    [Trait("Category", "Unit")]
    [Trait("Type", "Theory")]
    [Trait("Feature", "BasicMath")]
    public void Calculator_Add_TheoryTest(int a, int b, int expected)
    {
        var result = _calculator.Add(a, b);
        Assert.Equal(expected, result);
    }

    [Fact]
    [RequiresEnvironment("CI")]
    [OwnerTrait("devops.team")]
    [Trait("Category", "CI")]
    [Trait("Priority", "Low")]
    public void ContinuousIntegration_EnvironmentCheck_PassesInCIEnvironment()
    {
        // This test would check CI-specific configurations
        var environment = Environment.GetEnvironmentVariable("ENVIRONMENT") ?? "Development";
        
        // In a real scenario, this would validate CI environment setup
        Assert.NotNull(environment);
    }
}