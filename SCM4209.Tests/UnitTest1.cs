
using RentalService.Services;

namespace SCM4209.Tests;

public class RentalValidatorTests
{
    [Theory]
    [InlineData(2, 3, true)]
    [InlineData(1, 1, true)]
    [InlineData(5, 4, true)]
    [InlineData(0, 2, false)]
    [InlineData(-1, 2, false)]
    [InlineData(2, 0, false)]
    [InlineData(2, 5, false)]
    public void IsValid_ShouldReturnExpectedResult(
        int quantity, int days, bool expected)
    {
        var result = RentalValidator.IsValid(quantity, days);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("4209-R1", true)]
    [InlineData("4209-R2", true)]
    [InlineData("4209-R3", true)]
    [InlineData("4209-R99", false)]
    [InlineData("", false)]
    public void IsValidResourceId_ShouldReturnExpectedResult(
        string resourceId, bool expected)
    {
        var result = RentalValidator.IsValidResourceId(resourceId);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(2, 3, 6)]
    [InlineData(4, 2, 8)]
    [InlineData(1, 4, 4)]
    public void CalculateCredits_ShouldReturnCorrectValue(
        int quantity, int days, int expected)
    {
        var result = RentalValidator.CalculateCredits(quantity, days);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void CalculateCredits_ShouldThrowExceptionForInvalidInput()
    {
        Assert.Throws<ArgumentException>(
            () => RentalValidator.CalculateCredits(0, 3));
    }
}
