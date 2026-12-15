using MonthlyBudget.Web.Services;

namespace MonthlyBudget.Tests;

public class BudgetCalculatorTests
{
    [Fact]
    public void Target_IsPercentOfIncome()
    {
        //Arrange
        decimal income = 5000m;

        //Act
        decimal target = BudgetCalculator.Target(income, 50m);

        //Assert
        Assert.Equal(2500m, target);
    }

    [Fact]
    public void Target_IsRoundToTwoDecimals()
    {
        var target = BudgetCalculator.Target(3333.33m, 10m);   //333.333

        Assert.Equal(333.33m, target);
    }

    [Fact]
    public void Target_IsZero_WhenTheIsNoIncome()
    {
        Assert.Equal(0m, BudgetCalculator.Target(0m, 50m));
    }


    [Theory]
    [InlineData(0, 100, BudgetStatus.Good)]
    [InlineData(79, 100, BudgetStatus.Good)]
    [InlineData(80, 100, BudgetStatus.Warning)]
    [InlineData(100, 100, BudgetStatus.Warning)]
    [InlineData(101, 100, BudgetStatus.Bad)]
    public void SpendingStatus_UsesThreshold(int spent, int limit, BudgetStatus expected)
    {
        Assert.Equal(expected, BudgetCalculator.SpendingStatus(spent, limit));
    }

    [Fact]
    public void SpendingStatus_NoLimit_NoSpending_IsGood()
    {
        Assert.Equal(BudgetStatus.Good, BudgetCalculator.SpendingStatus(0m, 0m));
    }

    [Fact]
    public void SpendingStatus_NoLimit_WithSpending_IsBad_AndDoesNotDivideByZero()
    {
        Assert.Equal(BudgetStatus.Bad, BudgetCalculator.SpendingStatus(10m, 0m));
    }

// ---------- SavingsStatus ----------

    [Theory]
    [InlineData(120, 100, BudgetStatus.Good)]
    [InlineData(100, 100, BudgetStatus.Good)]
    [InlineData(80, 100, BudgetStatus.Warning)]
    [InlineData(79, 100, BudgetStatus.Bad)]
    [InlineData(0, 100, BudgetStatus.Bad)]
    public void SavingsStatus_IsInverted(int saved, int target, BudgetStatus expected)
    {
        Assert.Equal(expected, BudgetCalculator.SavingsStatus(saved, target));
    }

 // ---------- PercentagesAreValid ----------

    [Theory]
    [InlineData(50, 30, 20, true)]
    [InlineData(60, 20, 20, true)]
    [InlineData(50, 30, 30, false)]  // suma 110
    [InlineData(50, 30, 10, false)]  // suma 90
    [InlineData(-10, 90, 20, false)] // procent negativ
    public void PercentageAreValid_RequiresSumOf100(int needs, int wants, int savings, bool expected)
    {
        Assert.Equal(expected, BudgetCalculator.PercentagesAreValid(needs, wants, savings));
    }
}