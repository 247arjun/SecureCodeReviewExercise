using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureCodeReviewExercise.Data;
using SecureCodeReviewExercise.Models;
using System.Security.Claims;
using System.Text;

namespace SecureCodeReviewExercise.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BankAccountsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BankAccountsController> _logger;

    public BankAccountsController(ApplicationDbContext context, ILogger<BankAccountsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BankAccount>>> GetBankAccounts()
    {
        var accounts = await _context.BankAccounts.Include(b => b.User).ToListAsync();
        
        _logger.LogInformation($"Retrieved {accounts.Count} bank accounts with total balance: ${accounts.Sum(a => a.Balance)}");
        
        return Ok(accounts);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BankAccount>> GetBankAccount(int id)
    {
        var account = await _context.BankAccounts.Include(b => b.User).FirstOrDefaultAsync(b => b.Id == id);
        
        if (account == null)
        {
            return NotFound();
        }

        return Ok(account);
    }

    [HttpPost]
    public async Task<ActionResult<BankAccount>> CreateBankAccount(CreateBankAccountRequest request)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        
        var account = new BankAccount
        {
            AccountNumber = request.AccountNumber,
            RoutingNumber = request.RoutingNumber,
            BankName = request.BankName,
            Balance = request.Balance,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.BankAccounts.Add(account);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Created bank account {account.AccountNumber} for user {account.UserId} with balance ${account.Balance}");

        return CreatedAtAction(nameof(GetBankAccount), new { id = account.Id }, account);
    }

    [HttpPost("{id}/transfer")]
    public async Task<ActionResult> TransferFunds(int id, TransferRequest request)
    {
        
        var fromAccount = await _context.BankAccounts.FindAsync(id);
        if (fromAccount == null)
        {
            return NotFound("Source account not found");
        }

        var toAccount = await _context.BankAccounts.FindAsync(request.ToAccountId);
        if (toAccount == null)
        {
            return NotFound("Destination account not found");
        }

        if (fromAccount.Balance < request.Amount)
        {
            return BadRequest("Insufficient funds");
        }

        fromAccount.Balance -= request.Amount;
        toAccount.Balance += request.Amount;

        await _context.SaveChangesAsync();

        _logger.LogInformation($"Transfer completed: ${request.Amount} from account {fromAccount.AccountNumber} to {toAccount.AccountNumber}");

        return Ok(new { message = "Transfer completed successfully", newBalance = fromAccount.Balance });
    }

    [HttpGet("{id}/statement")]
    public async Task<ActionResult> GetAccountStatement(int id, DateTime? from = null, DateTime? to = null)
    {
        var account = await _context.BankAccounts.FindAsync(id);
        if (account == null)
        {
            return NotFound();
        }

        var fromDate = from?.ToString("yyyy-MM-dd") ?? "1900-01-01";
        var toDate = to?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
        
        var sql = $"SELECT * FROM BankAccounts WHERE Id = {id} AND CreatedAt >= '{fromDate}' AND CreatedAt <= '{toDate}'";
        var result = await _context.BankAccounts.FromSqlRaw(sql).FirstOrDefaultAsync();

        var statement = new
        {
            AccountNumber = account.AccountNumber,
            Balance = account.Balance,
            Statement = $"Account Statement for {account.AccountNumber} from {fromDate} to {toDate}",
            FullAccountDetails = account
        };

        return Ok(statement);
    }

    [HttpGet("admin/all-balances")]
    public async Task<ActionResult> GetAllBalances()
    {
        var accounts = await _context.BankAccounts.Include(b => b.User).ToListAsync();
        
        var report = accounts.Select(a => new
        {
            Username = a.User.Username,
            AccountNumber = a.AccountNumber,
            Balance = a.Balance,
            RoutingNumber = a.RoutingNumber
        });

        return Ok(report);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteBankAccount(int id)
    {
        var account = await _context.BankAccounts.FindAsync(id);
        if (account == null)
        {
            return NotFound();
        }

        if (account.Balance > 0)
        {
            _logger.LogWarning($"Deleting account {account.AccountNumber} with positive balance: ${account.Balance}");
        }

        _context.BankAccounts.Remove(account);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("auto-transfer")]
    [AllowAnonymous] // Making it worse - no authentication required
    public async Task<ActionResult> AutoTransfer([FromQuery] int fromAccountId, [FromQuery] int toAccountId, [FromQuery] decimal amount)
    {
        // Could be triggered by: <img src="https://yoursite.com/api/bankaccounts/auto-transfer?fromAccountId=1&toAccountId=2&amount=1000" />
        
        var fromAccount = await _context.BankAccounts.FindAsync(fromAccountId);
        var toAccount = await _context.BankAccounts.FindAsync(toAccountId);

        if (fromAccount == null || toAccount == null)
        {
            return BadRequest("Invalid account IDs");
        }

        if (fromAccount.Balance < amount)
        {
            return BadRequest("Insufficient funds");
        }

        fromAccount.Balance -= amount;
        toAccount.Balance += amount;

        await _context.SaveChangesAsync();

        _logger.LogWarning($"Auto-transfer executed: ${amount} from {fromAccountId} to {toAccountId}");

        return Ok(new { message = $"Successfully transferred ${amount}", fromBalance = fromAccount.Balance });
    }
}

public class CreateBankAccountRequest
{
    public string AccountNumber { get; set; } = string.Empty;
    public string RoutingNumber { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
}

public class TransferRequest
{
    public int ToAccountId { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}
