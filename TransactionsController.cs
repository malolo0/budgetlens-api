using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BudgetTracker.Api.Data;
using BudgetTracker.Api.DTOs;
using BudgetTracker.Api.Models;

namespace BudgetTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly AppDbContext _db;

    public TransactionsController(AppDbContext db)
    {
        _db = db;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<List<TransactionDto>>> GetAll(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int? categoryId,
        [FromQuery] decimal? minAmount,
        [FromQuery] decimal? maxAmount)
    {
        var query = _db.Transactions
            .Include(t => t.Category)
            .Where(t => t.UserId == CurrentUserId);

        if (from.HasValue) query = query.Where(t => t.Date >= from.Value);
        if (to.HasValue) query = query.Where(t => t.Date <= to.Value);
        if (categoryId.HasValue) query = query.Where(t => t.CategoryId == categoryId.Value);
        if (minAmount.HasValue) query = query.Where(t => t.Amount >= minAmount.Value);
        if (maxAmount.HasValue) query = query.Where(t => t.Amount <= maxAmount.Value);

        var result = await query
            .OrderByDescending(t => t.Date)
            .Select(t => new TransactionDto(
                t.Id, t.Amount, t.Date, t.Description, t.CategoryId, t.Category!.Name))
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TransactionDto>> GetById(int id)
    {
        var t = await _db.Transactions
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == CurrentUserId);

        if (t is null) return NotFound();

        return Ok(new TransactionDto(t.Id, t.Amount, t.Date, t.Description, t.CategoryId, t.Category!.Name));
    }

    [HttpPost]
    public async Task<ActionResult<TransactionDto>> Create(CreateTransactionDto dto)
    {
        var categoryOwned = await _db.Categories
            .AnyAsync(c => c.Id == dto.CategoryId && c.UserId == CurrentUserId);

        if (!categoryOwned) return BadRequest("Catégorie invalide.");

        var transaction = new Transaction
        {
            Amount = dto.Amount,
            Date = dto.Date,
            Description = dto.Description,
            CategoryId = dto.CategoryId,
            UserId = CurrentUserId
        };

        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();

        var category = await _db.Categories.FindAsync(dto.CategoryId);

        return Ok(new TransactionDto(
            transaction.Id, transaction.Amount, transaction.Date,
            transaction.Description, transaction.CategoryId, category!.Name));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateTransactionDto dto)
    {
        var transaction = await _db.Transactions
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);

        if (transaction is null) return NotFound();

        transaction.Amount = dto.Amount;
        transaction.Date = dto.Date;
        transaction.Description = dto.Description;
        transaction.CategoryId = dto.CategoryId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var transaction = await _db.Transactions
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == CurrentUserId);

        if (transaction is null) return NotFound();

        _db.Transactions.Remove(transaction);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // GET api/transactions/summary/by-category
    [HttpGet("summary/by-category")]
    public async Task<ActionResult<List<CategorySummaryDto>>> SummaryByCategory(
        [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var query = _db.Transactions
            .Include(t => t.Category)
            .Where(t => t.UserId == CurrentUserId);

        if (from.HasValue) query = query.Where(t => t.Date >= from.Value);
        if (to.HasValue) query = query.Where(t => t.Date <= to.Value);

        var result = await query
            .GroupBy(t => t.Category!.Name)
            .Select(g => new CategorySummaryDto(g.Key, g.Sum(t => t.Amount)))
            .ToListAsync();

        return Ok(result);
    }

    // GET api/transactions/summary/monthly?year=2026&month=8
    [HttpGet("summary/monthly")]
    public async Task<ActionResult<MonthlySummaryDto>> MonthlySummary(
        [FromQuery] int year, [FromQuery] int month)
    {
        var transactions = await _db.Transactions
            .Where(t => t.UserId == CurrentUserId && t.Date.Year == year && t.Date.Month == month)
            .ToListAsync();

        var income = transactions.Where(t => t.Amount > 0).Sum(t => t.Amount);
        var expense = transactions.Where(t => t.Amount < 0).Sum(t => t.Amount);

        return Ok(new MonthlySummaryDto(year, month, income, expense, income + expense));
    }
}
