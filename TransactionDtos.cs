namespace BudgetTracker.Api.DTOs;

public record CreateCategoryDto(string Name);

public record CategoryDto(int Id, string Name);

public record CreateTransactionDto(
    decimal Amount,
    DateTime Date,
    string? Description,
    int CategoryId
);

public record TransactionDto(
    int Id,
    decimal Amount,
    DateTime Date,
    string? Description,
    int CategoryId,
    string CategoryName
);

public record CategorySummaryDto(string CategoryName, decimal Total);

public record MonthlySummaryDto(int Year, int Month, decimal TotalIncome, decimal TotalExpense, decimal Net);
