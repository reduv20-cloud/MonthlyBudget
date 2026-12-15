namespace MonthlyBudget.Web.Services;

public enum BudgetStatus
{
    Good,           // Verde
    Warning,        // Galben
    Bad             // Rosu
}

public static class BudgetCalculator
{
    public const decimal WarningThreshold = 0.80m;

    public static decimal Target(decimal income, decimal targetPercent)
    {
        if (income <= 0 || targetPercent <= 0)
            return 0m;

        return Math.Round(income * targetPercent / 100, 2, MidpointRounding.AwayFromZero);
    }

    public static BudgetStatus SpendingStatus(decimal spent, decimal limit)
    {
        if (limit <= 0)
            return spent > 0 ? BudgetStatus.Bad : BudgetStatus.Good;

        var ratio = spent / limit;

        if (ratio < WarningThreshold) return BudgetStatus.Good;
        if (ratio <= 1m) return BudgetStatus.Warning;
        return BudgetStatus.Bad;
    }

    public static BudgetStatus SavingsStatus(decimal saved, decimal target)
    {
        if (target <= 0)
            return BudgetStatus.Good;

        var ratio = saved / target;

        if (ratio >= 1m) return BudgetStatus.Good;
        if (ratio >= WarningThreshold) return BudgetStatus.Warning;
        return BudgetStatus.Bad;
    }

    public static bool PercentagesAreValid(decimal needs, decimal wants, decimal savings)
        => needs >= 0 && wants >= 0 && savings >= 0 && needs + wants + savings == 100m;
}