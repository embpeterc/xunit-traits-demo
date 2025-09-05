using Xunit;
using XunitTraitsDemo.Core;

namespace XunitTraitsDemo.Tests;

public class CalculatorTests
{
    private readonly Calculator _calculator = new();

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "High")]
    public void Add_TwoPositiveNumbers_ReturnsSum()
    {
        var result = _calculator.Add(3, 5);
        Assert.Equal(8, result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "High")]
    public void Add_NegativeNumbers_ReturnsCorrectSum()
    {
        var result = _calculator.Add(-3, -5);
        Assert.Equal(-8, result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Medium")]
    public void Subtract_TwoNumbers_ReturnsCorrectDifference()
    {
        var result = _calculator.Subtract(10, 3);
        Assert.Equal(7, result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Medium")]
    public void Multiply_TwoNumbers_ReturnsProduct()
    {
        var result = _calculator.Multiply(4, 5);
        Assert.Equal(20, result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "High")]
    [Trait("Feature", "Division")]
    public void Divide_ValidNumbers_ReturnsQuotient()
    {
        var result = _calculator.Divide(10, 2);
        Assert.Equal(5.0, result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Critical")]
    [Trait("Feature", "Division")]
    [Trait("Type", "Exception")]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        Assert.Throws<DivideByZeroException>(() => _calculator.Divide(10, 0));
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "Medium")]
    [Trait("Type", "Math")]
    public void CalculateSquareRoot_PositiveNumber_ReturnsCorrectValue()
    {
        var result = _calculator.CalculateSquareRoot(16);
        Assert.Equal(4.0, result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    [Trait("Priority", "High")]
    [Trait("Type", "Exception")]
    public void CalculateSquareRoot_NegativeNumber_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _calculator.CalculateSquareRoot(-4));
    }
}